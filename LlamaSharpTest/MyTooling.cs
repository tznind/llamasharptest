using LlamaSharpTest.Database;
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
        public static string GetModelPromptQwen(IEnumerable<IToolCallHandler> tools)
        {
            var toolSchemas = string.Join(Environment.NewLine, tools.Select(t => t.GetSchemas().Trim()));

            return  $$""""
                        # Tools

                        You have access to the following functions:

                        <tools>
                        {{toolSchemas}}
                        </tools>

                        If you choose to call a function ONLY reply in the following format with NO suffix:

                        <tool_call>
                        <function=example_function_name>
                        <parameter=example_parameter_1>
                        value_1
                        </parameter>
                        </function>
                        </tool_call>
                       
                        """";
        }
    }
}
