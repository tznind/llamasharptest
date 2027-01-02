using LLama;
using LLama.Common;
using LlamaSharpTest.Database;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace LlamaSharpTest
{
    internal class Orchestrator
    {
        private ChatSession session;
        private InferenceParams inferenceParams;
        private readonly IModelOutput modelOutput;
        private readonly IToolCallHandler[] handlers;

        public bool Pause;
        public bool Stop;

        public Orchestrator(ChatSession session, InferenceParams inferenceParams, IModelOutput modelOutput, IToolCallHandler[] handlers)
        {
            this.session = session;
            this.inferenceParams = inferenceParams;
            this.modelOutput = modelOutput;
            this.handlers = handlers;
        }


        internal async Task RunMainLoop(Func<string> getInput)
        {
            string userInput = getInput();

            while (userInput != "exit")
            {
                modelOutput.Started();
                var commands = await ProcessRequest(new ChatHistory.Message(AuthorRole.User, userInput));
                await HandleCommands(commands);
                modelOutput.Stopped();

                Stop = false;
                Pause = false;

                userInput = getInput();
            }
        }

        private async Task HandleCommands(IEnumerable<ICommand> commands)
        {
            foreach (var c in commands)
            {
                if (c is FinalOutput fo)
                {
                    modelOutput.Output(fo.Content);
                }
                else if (c is ToolCall tc)
                {
                    var handler = handlers.FirstOrDefault(t => t.IsSupportedToolCall(tc));

                    if(handler != null)
                    {
                        try
                        {
                            var result = await handler.ProcessAsync(tc);
                            
                            var resultJson = JsonSerializer.Serialize(result);

                            var followon = await ProcessRequest(new ChatHistory.Message(AuthorRole.User,
                                $"Tool result from {tc.Name}: {resultJson}"));
                            await HandleCommands(followon);
                        }
                        catch(Exception ex)
                        {
                            var followon = await ProcessRequest(new ChatHistory.Message(AuthorRole.User,
                                $"Tool call {tc.Name} failed: {ex.Message}"));
                            await HandleCommands(followon);

                        }
                    }
                }
            }
        }

        private async Task<IEnumerable<ICommand>> ProcessRequest(ChatHistory.Message message)
        {
            var parser = new InputStreamParser();

            await foreach ( // Generate the response streamingly.
                    var text
                    in session.ChatAsync(message,
                        inferenceParams))
            {
                if(Stop)
                {
                    break;
                }

                while(Pause)
                {
                    await Task.Delay(100);
                }

                parser.Append(text);
                modelOutput.OutputRaw(text);

                if (parser.Stop)
                {
                    return parser.Commands;
                }
            }

            if (!parser.Commands.Any())
                return parser.CoerceCommand();

            return [];
        }
    }
}
