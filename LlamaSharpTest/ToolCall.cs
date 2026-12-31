namespace LlamaSharpTest
{
    class ToolCall : ICommand
    {
        public string Name { get; set; }
        public Dictionary<string, object> Arguments { get; set; }
    }

    class ToolCallResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}
