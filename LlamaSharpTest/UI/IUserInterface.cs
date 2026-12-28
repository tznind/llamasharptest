namespace LlamaSharpTest
{
    internal interface IUserInterface : IModelOutput, IPromptGenerator
    {
        public event Action<string> Save;
        public event Action<string> Load;
    }
}