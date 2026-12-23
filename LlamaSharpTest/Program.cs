using LLama;
using LLama.Common;
using LLama.Transformers;
using LlamaSharpTest;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

string modelPath = @"C:\Users\44777\Downloads\Qwen2.5-7B-Instruct-Q4_K_M.gguf"; // change it to your own model path.

var parameters = new ModelParams(modelPath)
{
    ContextSize = 1024, // The longest length of chat as memory.
    GpuLayerCount = 5 // How many layers to offload to GPU. Please adjust it according to your GPU memory.
};

using var model = LLamaWeights.LoadFromFile(parameters);
using var context = model.CreateContext(parameters);
var executor = new InteractiveExecutor(context);

// Add chat histories as prompt to tell AI how to act.
var chatHistory = new ChatHistory();
chatHistory.AddMessage(AuthorRole.System, MyTooling.ModelPrompt);

ChatSession session = new(executor, chatHistory);

session.WithHistoryTransform(
    new PromptTemplateTransformer(model, withAssistant: true)
);

InferenceParams inferenceParams = new InferenceParams()
{
    MaxTokens = 512, // No more than 256 tokens should appear in answer. Remove it if antiprompt is enough for control.
};

Console.ForegroundColor = ConsoleColor.Yellow;
Console.Write("The chat session has started.\nUser: ");
Console.ForegroundColor = ConsoleColor.Green;
string userInput = Console.ReadLine() ?? "";

while (userInput != "exit")
{
    StringBuilder sb = new StringBuilder();

    int bracerParity = 0;
    bool sawOpen = false;

    await foreach ( // Generate the response streamingly.
        var text
        in session.ChatAsync(
            new ChatHistory.Message(AuthorRole.User, userInput),
            inferenceParams))
    {
        bracerParity += text.Count('{');
        bracerParity -= text.Count('}');

        if(!sawOpen)
        {
            sawOpen = text.Contains("{");
        }

        sb.Append(text);

        if(bracerParity == 0 && sawOpen)
        {
            break;
        }
    }


    Console.ForegroundColor = ConsoleColor.White;

    var rawOut = sb.ToString();

    var start = rawOut.IndexOf('{');
    var end = rawOut.LastIndexOf('}');

    if (start != -1 && end != -1)
    {
        rawOut = rawOut.Substring(start, (end - start) +1);
    }

    JsonDocument doc = null;
    try
    {
        doc = JsonDocument.Parse(rawOut);
    }
    catch(Exception)
    {
        // LLM did not output pure json
        Console.WriteLine(sb.ToString());
    }

    if(doc?.RootElement.TryGetProperty("type",out var type) ?? false)
    {
        if(type.GetString() == "final")
        {
            if(doc.RootElement.TryGetProperty("content", out var content))
            {
                Console.WriteLine(content);
            }
        }
        else if(type.GetString()=="tool_call")
        {
            var call = doc.RootElement.Deserialize<ToolCall>(new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });


            if(call?.Name == "roll_dice")
            {
                var roll = Random.Shared.Next(1, 7) +
                Random.Shared.Next(1, 7);

                var stat = call?.Arguments["stat"];

                if(stat is int i)
                {
                    roll += i;
                }
                else if(stat is string str)
                {
                    if(int.TryParse( str, out var i2))
                    {
                        roll += i2;
                    }
                }

                session.AddAssistantMessage(
                    $"Tool result from roll_dice: {{\"roll\": {roll}}}");
            }
        }
    }

    Console.ForegroundColor = ConsoleColor.Green;
    userInput = Console.ReadLine() ?? "";
    
}

class ToolCall
{
    public string Name { get; set; }
    public Dictionary<string,object> Arguments { get; set; }
}