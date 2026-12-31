using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;
using Terminal.Gui.Input;

namespace LlamaSharpTest.Database
{
    internal class MyDatabase
    {
        const string db = "./settings/data.db";

        public void Setup()
        {
            using var connection = new SqliteConnection($"Data Source={db}");

            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
                """
                CREATE TABLE IF NOT EXISTS kvp (key VARCHAR PRIMARY KEY, value VARCHAR);
                """;

            command.ExecuteNonQuery();
        }

        public async IAsyncEnumerable<string> ListKeysAsync()
        {
            using var connection = new SqliteConnection($"Data Source={db}");

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                                    SELECT key
                                    FROM kvp
                                """;

            using var r = await command.ExecuteReaderAsync();

            while(await r.ReadAsync())
            {
                yield return r.GetString("key");
            }
        }

        public async Task<string?> GetValueAsync(string key)
        {
            using var connection = new SqliteConnection($"Data Source={db}");

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                                    SELECT value
                                    FROM kvp
                                    WHERE key = $key
                                """;
            command.Parameters.AddWithValue("$key", key);

            return await command.ExecuteScalarAsync() as string;
        }

        public async Task SetValueAsync(string key, string value)
        {
            using var connection = new SqliteConnection($"Data Source={db}");

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                                    INSERT INTO kvp (key, value)
                                        VALUES($key, $value) 
                                        ON CONFLICT(key) 
                                        DO UPDATE SET value=excluded.value;
                                """;
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value);

            await command.ExecuteNonQueryAsync();
        }


        public async Task DeleteValueAsync(string key)
        {
            using var connection = new SqliteConnection($"Data Source={db}");

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = """
                                    DELETE
                                    FROM kvp
                                    WHERE key = $key
                                """;
            command.Parameters.AddWithValue("$key", key);

            await command.ExecuteNonQueryAsync();
        }

        internal async Task VerifyCrud()
        {
            var v = await GetValueAsync("test");


            await SetValueAsync("test", "hello");
            v = await GetValueAsync("test");
            Debug.Assert(v == "hello", "Insert failed to set value correctly");

            await SetValueAsync("test", "hello2");
            v = await GetValueAsync("test");
            Debug.Assert(v == "hello2", "Upsert failed to set value correctly");

            var keys = await ListKeysAsync().ToArrayAsync();
            Debug.Assert( keys.Contains("test"), "List keys failed to find test key");

            await DeleteValueAsync("test");
            v = await GetValueAsync("test");
            Debug.Assert(v == null,"Delete failed to clear value");



        }
    }
}
