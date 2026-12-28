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
            _sb.Append(text);

            var raw = _sb.ToString();
            var start = raw.IndexOf('{');

            if(start != -1)
            {
                raw = raw.Substring(start);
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
    }

    public interface ICommand
    {

    }
}
