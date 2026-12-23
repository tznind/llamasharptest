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
Console.WriteLine("The chat session has started");

var orchestrator = new Orchestrator(session, inferenceParams);

await orchestrator.RunMainLoop(() => {

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("User:");
    return Console.ReadLine() ?? "";
});