namespace LlamaSharpTest
{
    internal interface IUserInterface : IModelOutput, IPromptGenerator
    {
        public event Action Save;
    }
}