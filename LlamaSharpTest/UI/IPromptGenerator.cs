namespace LlamaSharpTest
{
    internal interface IPromptGenerator
    {
        public event Action<string> PromptGenerated;


        /// <summary>
        /// Called when the UI wants to temporarily pause currently executing inferencing
        /// </summary>
        public event Action Pause;

        /// <summary>
        /// Called when the UI wants to resume temporary <see cref="Pause"/>
        /// </summary>
        public event Action Resume;

        /// <summary>
        /// Called when the UI wants to stop all currently executing prompts
        /// </summary>
        public event Action Stop;
    }
}