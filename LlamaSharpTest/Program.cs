using LLama;
using LLama.Common;
using LLama.Transformers;
using LlamaSharpTest;
using Terminal.Gui.App;

string modelPath = @"C:\Users\44777\Downloads\Qwen2.5-7B-Instruct-Q4_K_M.gguf"; // change it to your own model path.

using (var app = Application.Create())
{
    app.Init();

    MainWindow mw = new();
    Machine m = new Machine(mw);

    var settingsFileModel = "./settings/model.txt";

    if (File.Exists(settingsFileModel))
    {
        modelPath = File.ReadAllText(settingsFileModel).Trim();
    }

    var _ = Task.Run(()=>m.LoadAndRunAsync(modelPath));
    app.Run(mw);
}
