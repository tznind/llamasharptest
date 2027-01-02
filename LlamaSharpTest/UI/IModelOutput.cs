using LLama.Native;

namespace LlamaSharpTest
{
    public interface IModelOutput
    {
        // TODO: Add zones
        public void Output(string gameOutput);
        void OutputLlamaLog(LLamaLogLevel level, string message);
        void OutputRaw(string text);

        /// <summary>
        /// Called when Inferencing starts streaming content
        /// </summary>
        void Started();

        /// <summary>
        /// Called when Inferencing stops due to model turn over (not called for pause)
        /// </summary>
        void Stopped();
    }
}