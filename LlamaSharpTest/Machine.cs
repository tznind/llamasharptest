using LLama;
using LLama.Common;
using LLama.Native;
using LLama.Transformers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace LlamaSharpTest;

internal class Machine
{
    IModelOutput output;

    ConcurrentQueue<string> prompts = new ConcurrentQueue<string>();
    private ChatSession _session;

    public Machine(IUserInterface ui)
    {
        output = ui;
        ui.PromptGenerated += (s) => prompts.Enqueue(s);
        ui.Save += (dir) => {
            _session?.SaveSession(dir);


            // We seem to have to delete HistoryTransform.json or it won't load, file only seems to have 
            // {"Name":"PromptTemplateTransformer","Data":{}}

            var ht = Directory.GetFiles(dir, "HistoryTransform.json").FirstOrDefault();
            if(ht != null)
            {
                File.Delete(ht);
            }


        };
        ui.Load += (dir) => { 
            _session?.LoadSession(dir);

            // TODO: Populate with latest message

            // TODO: Seems to loose json formatting prompt
            var last = _session?.History.Messages.LastOrDefault();

            if(last?.AuthorRole == AuthorRole.Assistant)
            {
                // TODO Orchestrator should handle this
                output.Output(last.Content);
            }
        };
    }
    public async Task LoadAndRunAsync(string modelPath)
    {

        var parameters = new ModelParams(modelPath)
        {
            ContextSize = 262144, // The longest length of chat as memory.
            GpuLayerCount = 20, // How many layers to offload to GPU. Please adjust it according to your GPU memory.

            // Keep KV cache in system RAM instead of VRAM
            NoKqvOffload = true,

            // Reasonable processing batch sizes
            BatchSize = 512,
            UBatchSize = 512,

            // Explicitly disable Flash Attention
            FlashAttention = false
        };

        NativeLogConfig.llama_log_set((level, message) =>
        {
            output.OutputLlamaLog(level, message);
        });

        using var model = LLamaWeights.LoadFromFile(parameters);
        using var context = model.CreateContext(parameters);
        var executor = new InteractiveExecutor(context);

        // Add chat histories as prompt to tell AI how to act.
        var chatHistory = new ChatHistory();
        chatHistory.AddMessage(AuthorRole.System, MyTooling.ModelPrompt);

        ChatSession session = new(executor, chatHistory);
        _session = session;

        session.WithHistoryTransform(
            new PromptTemplateTransformer(model, withAssistant: true)
        );

        InferenceParams inferenceParams = new InferenceParams()
        {
            MaxTokens = -1,
            OverflowStrategy = ContextOverflowStrategy.TruncateAndReprefill,
            ContextTruncationPercentage = 0.2f,
            TokensKeep = 512

        };


        var orchestrator = new Orchestrator(session, inferenceParams,output);

        await orchestrator.RunMainLoop(() => {

            while(true)
            {
                if (prompts.TryDequeue(out var str))
                    return str;

                Task.Delay(50).Wait();
            }
        });
    }
}
