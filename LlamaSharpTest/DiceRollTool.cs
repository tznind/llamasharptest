using LLama.Common;
using LlamaSharpTest.Database;

namespace LlamaSharpTest
{
    internal class DiceRollTool : IToolCallHandler
    {
        public string GetSchemas()
        {

            return """
                {"name":"roll_dice","description":"Roll 2 six sided dice and add the modifier","parameters":{"type":"object","properties":{"modifier":{"type":"string"}},"required":["modifier"]}}
               """;
        }

        public bool IsSupportedToolCall(ToolCall tc)
        {

            return tc.Name == "roll_dice";
        }

        public Task<ToolCallResult> ProcessAsync(ToolCall tc)
        {
            var roll = Random.Shared.Next(1, 7) +
              Random.Shared.Next(1, 7);

            var stat = tc?.Arguments["stat"];

            if (stat is int i)
            {
                roll += i;
            }
            else if (stat is string str)
            {
                if (int.TryParse(str, out var i2))
                {
                    roll += i2;
                }
            }

            return Task.FromResult(new ToolCallResult()
            {
                Success = true,
                Message = roll.ToString()
            });
        }
    }
}
