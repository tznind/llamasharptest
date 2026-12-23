using System;
using System.Collections.Generic;
using System.Text;

namespace LlamaSharpTest
{
    internal class MyTooling
    {
        /// <summary>
        /// How we establish to the LLM how it should invoke tools
        /// </summary>
        public const string ModelPrompt = """"
            You have access to the following tools:

            roll_dice:
            Rolls 2 six sided dice + stat.
            Arguments:
            - stat: A relevant player character stat to add to the roll, between -2 and +3.

            IMPORTANT:
            When you need to use a tool, respond ONLY with JSON in this format:

            {
              "type": "tool_call",
              "name": "roll_dice",
              "arguments": {
                "stat": 2
              }
            }

            When you want to respond normally, use:

            {
              "type": "final",
              "content": "Your response to the user"
            }

            Never claim a tool succeeded unless you received a successful tool result.
            """";
    }
}
