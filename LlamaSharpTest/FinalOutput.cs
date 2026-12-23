using System.Text.Json;

namespace LlamaSharpTest
{
    internal class FinalOutput : ICommand
    {
        public string Content { get; set; }

        public FinalOutput(string content)
        {
            this.Content = content;
        }
    }
}