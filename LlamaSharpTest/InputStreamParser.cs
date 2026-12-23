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

        public StringBuilder _sb = new StringBuilder();

        private bool _seenOpen = false;
        private int _opens = 0;
        private int _closes = 0;

        public void Append(string text)
        {
            // TODO: Brittle
            _opens += text.Count('{');
            _closes += text.Count('}');

            _sb.Append(text);

            if(!_seenOpen)
            {
                _seenOpen = text.Contains('{');
            }

            Stop = _seenOpen && _opens == _closes;

            if(Stop)
            {
                _commands = Parse(_sb.ToString()).ToList();
            }
        }
        internal IEnumerable<ICommand> Parse(string str)
        {
            // TODO: Brittle
            var start = str.IndexOf('{');
            var end = str.LastIndexOf('}');

            if (start != -1 && end != -1)
            {
                str = str.Substring(start, (end - start) + 1);
            }

            JsonDocument doc = null;
            try
            {
                doc = JsonDocument.Parse(str);
            }
            catch (Exception)
            {
                // LLM did not output pure json
                Console.WriteLine("INCOMPREHENSIBLE OUTPUT:" + str);
                yield break;
            }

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
