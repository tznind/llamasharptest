using System.Text.Json;

namespace LlamaSharpTest
{
    class ToolCall : ICommand
    {
        public string Name { get; set; }
        public Dictionary<string, object> Arguments { get; set; }

        internal string? GetStringArgumentOrNull(string argName)
        {
            if(!Arguments.ContainsKey(argName))
            {
                return null;
            };

            if(Arguments[argName] is JsonElement je)
            {
                return je.GetString();
            }

            return Arguments[argName].ToString();
        }
    }

    class ToolCallResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}
