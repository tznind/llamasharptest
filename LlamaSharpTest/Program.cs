using LLama;
using LLama.Common;
using LLama.Transformers;
using LlamaSharpTest;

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
    await foreach ( // Generate the response streamingly.
        var text
        in session.ChatAsync(
            new ChatHistory.Message(AuthorRole.User, userInput),
            inferenceParams))
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(text);
    }
    Console.ForegroundColor = ConsoleColor.Green;
    userInput = Console.ReadLine() ?? "";
}