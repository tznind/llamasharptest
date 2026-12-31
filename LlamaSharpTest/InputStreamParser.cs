using CommunityToolkit.HighPerformance.Buffers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Windows.Input;

namespace LlamaSharpTest
{
    internal class InputStreamParser
    {
        public bool Stop { get; private set; } =  false;

        private List<ICommand> _commands = new List<ICommand>();
        public IReadOnlyCollection<ICommand> Commands => _commands.AsReadOnly();

        private StringBuilder _sb = new StringBuilder();


        public void Append(string text)
        {

            //TODO: Detect <think>
            _sb.Append(text);

            var raw = _sb.ToString();
            var start = raw.IndexOf('{');

            if(start != -1)
            {
                raw = raw.Substring(start);

                // TODO: we can do better than this with a state machine and likely get rid of coerce commands entirely
                raw = raw.Replace("\\", "");
            }

            try
            {

                using var doc = JsonDocument.Parse(raw);

                Stop = true;
                _commands = Parse(doc).ToList();
            }
            catch (JsonException)
            {
                // Not complete or not valid JSON yet.
            }
        }
        internal IEnumerable<ICommand> Parse(JsonDocument doc)
        {
            if (doc?.RootElement.TryGetProperty("type", out var type) ?? false)
            {
                if (type.GetString() == "final")
                {
                    if (doc.RootElement.TryGetProperty("content", out var content))
                    {
                        yield return new FinalOutput(content.ToString());
                    }
                }
                else if (type.GetString() == "tool_call")
                {
                    var call = doc.RootElement.Deserialize<ToolCall>(new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if(call != null)
                    {
                        yield return call;
                    }
                }
            }
        }

        /// <summary>
        /// Attempt to force some kind of output out of the system
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        internal IEnumerable<ICommand> CoerceCommand()
        {
            var raw = _sb.ToString();
            var start = raw.IndexOf('{');

            if (start != -1)
            {
                raw = raw.Substring(start);
            }
            IEnumerable<ICommand> cmds;

            if (TryParse(raw, out cmds))
            {
                return cmds;
            }

            // LLM is trying to output json just not succeeding
            if(raw.Count('{') == 1)
            {
                // Some LLMs forget the closing curly bracer
                if (TryParse(raw + '}', out cmds))
                {
                    return cmds;
                }

                // Or are in middle of outputting
                if (TryParse(raw + "\"}", out cmds))
                {
                    return cmds;
                }
            }

            // Its not json or completely mangled json, just return it verbatim
            return [new FinalOutput(raw)];
        }

        private bool TryParse(string raw, out IEnumerable<ICommand> cmds)
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);

                Stop = true;
                cmds = Parse(doc);
                return true;
            }
            catch (JsonException)
            {
                // Not complete or not valid JSON yet.
            }
            cmds = Enumerable.Empty<ICommand>();
            return false;
        }
    }

    public interface ICommand
    {

    }
}
