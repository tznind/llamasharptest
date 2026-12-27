namespace LlamaSharpTest
{
    internal interface IPromptGenerator
    {
        public event Action<string> PromptGenerated;
    }
}