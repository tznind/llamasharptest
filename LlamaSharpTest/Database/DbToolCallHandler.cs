using System;
using System.Collections.Generic;
using System.Text;
using static Terminal.Gui.Views.SpinnerStyle;

namespace LlamaSharpTest.Database
{
    internal class DbToolCallHandler : IToolCallHandler
    {
        private readonly MyDatabase db;

        public DbToolCallHandler(MyDatabase db)
        {
            this.db = db;
        }

        public string GetSchemas()
        {
            return """
                   {"name":"list","description":"Get the key names of stored information, e.g. background, character etc.","parameters":{"type":"object","properties":{}}}
                   {"name":"get","description":"Get the value of a specific key","parameters":{"type":"object","properties":{"key":{"type":"string"}},"required":["key"]}}
                   {"name":"set","description":"Update or create a key with the provided value","parameters":{"type":"object","properties":{"key":{"type":"string"},"value":{"type":"string"}},"required":["key","value"]}}
                   {"name":"delete","description":"Delete a key","parameters":{"type":"object","properties":{"key":{"type":"string"}},"required":["key"]}}
                   """;
        }

        public bool IsSupportedToolCall(ToolCall tc)
        {
            return tc.Name == "get" ||
                tc.Name == "set" ||
                tc.Name == "list" ||
                tc.Name == "delete"; 
        }

        public async Task<ToolCallResult> ProcessAsync(ToolCall tc)
        {
            if (tc.Name == "list")
            {
                var arr = await db.ListKeysAsync().ToArrayAsync();

                return new ()
                {
                    Success = true,
                    Message = string.Join('\n', arr)
                };
            }

            var k = tc.GetStringArgumentOrNull("key");

            if (string.IsNullOrWhiteSpace(k))
            {
                return new ()
                {
                    Success = false,
                    Message = "Key not specified"
                };
            }

            if (tc.Name == "get")
            {
                return new()
                {
                    Success = true,
                    Message = await db.GetValueAsync(k)
                };
            }

            if (tc.Name == "delete")
            {
                await db.DeleteValueAsync(k);

                return new()
                {
                    Success = true,
                    Message = "value deleted"
                };
            }

            if (tc.Name == "set")
            {
                var val = tc.GetStringArgumentOrNull("value");

                if (string.IsNullOrWhiteSpace(val))
                {
                    return new()
                    {
                        Success = false,
                        Message = "Value not specified"
                    };
                }

                await db.SetValueAsync(k,val);

                return new()
                {
                    Success = true,
                    Message = "Value set"
                };
            }

            return new()
            {
                Success = false,
                Message = "Operation not understood"
            };
        }
    }
}
