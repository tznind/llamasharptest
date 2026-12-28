using LLama.Native;

namespace LlamaSharpTest
{
    public interface IModelOutput
    {
        // TODO: Add zones
        public void Output(string gameOutput);
        void OutputLlamaLog(LLamaLogLevel level, string message);
        void OutputRaw(string text);
    }
}