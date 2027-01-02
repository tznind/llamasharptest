namespace LlamaSharpTest.Database
{
    internal interface IToolCallHandler
    {
        public bool IsSupportedToolCall(ToolCall tc);
        public Task<ToolCallResult> ProcessAsync(ToolCall tc);

        public string GetSchemas();
    }
}