using LLama;
using LLama.Common;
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

        public Orchestrator(ChatSession session, InferenceParams inferenceParams, IModelOutput modelOutput)
        {
            this.session = session;
            this.inferenceParams = inferenceParams;
            this.modelOutput = modelOutput;
        }


        internal async Task RunMainLoop(Func<string> getInput)
        {
            string userInput = getInput();

            while (userInput != "exit")
            {
                var commands = await ProcessRequest(new ChatHistory.Message(AuthorRole.User, userInput));
                await HandleCommands(commands);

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
                    if (tc?.Name == "roll_dice")
                    {
                        var roll = Random.Shared.Next(1, 7) +
                        Random.Shared.Next(1, 7);

                        var stat = tc?.Arguments["stat"];

                        if (stat is int i)
                        {
                            roll += i;
                        }
                        else if (stat is string str)
                        {
                            if (int.TryParse(str, out var i2))
                            {
                                roll += i2;
                            }
                        }

                        var followon = await ProcessRequest(new ChatHistory.Message(AuthorRole.User,
                            $"Tool result from roll_dice: {{\"roll\": {roll}}}"));
                        await HandleCommands(followon);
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
