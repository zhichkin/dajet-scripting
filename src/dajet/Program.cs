using DaJet.Data;
using DaJet.Json;
using DaJet.Metadata;
using DaJet.Scripting;
using DaJet.Scripting.Model;
using DaJet.TypeSystem;
using System.Data.Common;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using System.Timers;

namespace DaJet.Host
{
    internal class Program
    {
        private static readonly string MS_UNF = "Data Source=Z-NOTEBOOK;Initial Catalog=unf;Integrated Security=True;Encrypt=False;";
        private static readonly string PG_UNF = "Host=127.0.0.1;Port=5432;Database=unf;Username=postgres;Password=postgres;";
        private static readonly string MS_TEST = "Data Source=Z-NOTEBOOK;Initial Catalog=test;Integrated Security=True;Encrypt=False;";
        private static readonly string PG_TEST = "Host=localhost;Port=5432;Database=test;Username=postgres;Password=postgres;";
        private static DaJetHost _host;
        private static System.Timers.Timer _heartbeat;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
        static void Main(string[] args)
        {
            JsonOptions.Converters.Add(new EntityJsonConverter());
            JsonOptions.Converters.Add(new DataTypeJsonConverter());
            JsonOptions.Converters.Add(new DataObjectJsonConverter());
            JsonOptions.Converters.Add(new JsonStringEnumConverter());
            
            MetadataProvider.Add("MS_UNF", DataSourceType.SqlServer, in MS_UNF);
            MetadataProvider.Add("PG_UNF", DataSourceType.PostgreSql, in PG_UNF);
            MetadataProvider.Add("MS_TEST", DataSourceType.SqlServer, in MS_TEST);
            MetadataProvider.Add("PG_TEST", DataSourceType.PostgreSql, in PG_TEST);

            _host = DaJetHost.Create("scripts").Run(); Heartbeat();
            //DaJetHost host = DaJetHost.Create("scripts").Run();
            //DaJetHost host = DaJetHost.Create("scripts").ReadOnly().Run();

            //TestInputParameters();

            //TranspileScript("transpile/test.djs");

            //DataObject parameters = new();
            //parameters.SetValue("Отправитель", "PG_TEST");
            //parameters.SetValue("Получатель",  "MS_TEST");
            //_ = host.RunAsync("exchange/stream-pg-ms.djs", in parameters).ContinueWith(ShowAsyncResult);

            //_ = _host.RunAsync("kafka/producer/test.djs").ContinueWith(ShowAsyncResult);
            //_ = _host.RunAsync("kafka/consumer/test.djs").ContinueWith(ShowAsyncResult);

            //StopRunningHost();

            //_ = _host.RunAsync("select/star/simple.djs").ContinueWith(ShowAsyncResult);

            //Task<object> task = _host.RunAsync("flow_control/try-finally-cancel.djs");
            //try
            //{
            //    using (CancellationTokenSource cts = new(TimeSpan.FromSeconds(5)))
            //    {
            //        cts.Token.Register(() => _host.Cancel(task.Id)); task.Wait();
            //    }
            //}
            //catch { } ShowAsyncResult(task);

            //DataObject parameters = new();
            //parameters.SetValue("input", "test input");

            //Stopwatch watch = new();
            //watch.Start();
            //Task<object> task = _host.RunAsync("host/cancel.djs", parameters); // host/sleep.djs
            //try
            //{
            //    //task.Wait();

            //    using (CancellationTokenSource cts = new(TimeSpan.FromSeconds(5)))
            //    {
            //        cts.Token.Register(() => _host.Cancel(task.Id)); task.Wait();
            //    }
            //}
            //catch { }
            //watch.Stop();
            //ShowAsyncResult(task);
            //Console.WriteLine($"Elapsed {watch.ElapsedMilliseconds} ms");

            TestIssue(28);

            Console.WriteLine("Press any key to continue ..."); _ = Console.ReadKey(true);
        }
        private static void ShowAsyncResult(Task<object> task)
        {
            if (task.IsCompletedSuccessfully)
            {
                object value = task.Result;

                if (value is not null)
                {
                    string json = JsonSerializer.Serialize(value, value.GetType(), JsonOptions);

                    Console.WriteLine($"Task [{task.Id}] return value:");
                    Console.WriteLine(json);
                }
                else
                {
                    Console.WriteLine($"Task [{task.Id}] returned null value.");
                }
            }
            else if (task.IsCanceled)
            {
                Console.WriteLine($"Task [{task.Id}] is canceled.");
            }
            else // IsFaulted
            {
                Exception error = task.Exception.Flatten().InnerException;

                Console.WriteLine($"Task [{task.Id}] is faulted: {error.Message}");
            }
        }
        private static void Heartbeat()
        {
            System.Timers.Timer timer = new();

            if (Interlocked.CompareExchange(ref _heartbeat, timer, null) is not null)
            {
                timer.Dispose();
            }
            else
            {
                _heartbeat.AutoReset = true;
                _heartbeat.Elapsed += ShowRunningTasks;
                _heartbeat.Interval = TimeSpan.FromSeconds(1).TotalMilliseconds;
            }

            _heartbeat.Start();
        }
        private static void StopRunningHost()
        {
            for (int i = 0; i < 3; i++)
            {
                DataObject parameters = new();
                parameters.SetValue("input", $"test {i}");
                _ = _host.RunAsync("host/sleep.djs", parameters).ContinueWith(ShowAsyncResult);
            }

            using (CancellationTokenSource cts = new(TimeSpan.FromSeconds(5)))
            {
                cts.Token.Register(() => _host.Stop());

                Console.WriteLine("Wait host to stop ..."); _ = Console.ReadKey(true);
            }
        }
        private static void ShowRunningTasks(object sender, ElapsedEventArgs args)
        {
            foreach (RunningTaskStatus status in _host.GetRunningTasks())
            {
                Console.WriteLine(status.ToString());
            }
        }

        private static void TestInputParameters()
        {
            DataObject parameters;

            //using (StreamReader reader = new(Path.Combine(_host.RootPath, "parameters.json"), Encoding.UTF8))
            //{
            //    string json = reader.ReadToEnd();

            //    parameters = JsonSerializer.Deserialize<DataObject>(json, JsonOptions);
            //}

            parameters = new DataObject();
            parameters.SetValue("boolean", true);
            parameters.SetValue("integer", 100);
            parameters.SetValue("big_int", 333L);
            parameters.SetValue("int32_to_int64", 333); // int -> long
            parameters.SetValue("int64_to_int32", 9876543210L); // long -> int
            parameters.SetValue("decimal", new decimal(123.00));
            parameters.SetValue("int32_to_dec", 321);
            parameters.SetValue("int64_to_dec", 9876543210L);
            parameters.SetValue("datetime", new DateTime(2026, 8, 1, 12, 34, 56));
            parameters.SetValue("string", "Это строка");
            parameters.SetValue("str_date", "2027-01-01 12:34:56");
            parameters.SetValue("str_uuid", "11111111-2222-3333-4444-555555555555");
            parameters.SetValue("str_entity", "{111:11111111-2222-3333-4444-555555555555}");
            parameters.SetValue("binary", Convert.FromHexString("DEADBEEF"));
            parameters.SetValue("uuid", new Guid("11111111-2222-3333-4444-555555555555"));
            parameters.SetValue("entity", new Entity(111, new Guid("11111111-2222-3333-4444-555555555555")));
            parameters.SetValue("array_empty", new List<DataObject>(0));
            parameters.SetValue("array_string", new List<string>() { "aaa", "bbb", "ccc" });
            //parameters.SetValue("string_to_array", "abc");
            //parameters.SetValue("array_to_string", new List<string>() { "abc" });
            parameters.SetValue("union_boolean", new Union.CaseBoolean(true)); // throws error !
            //parameters.SetValue("union_boolean", true); // does not throw error

            _ = _host.RunAsync("declare/parameters.djs", in parameters).ContinueWith(ShowAsyncResult);

            //_ = _host.RunAsync("declare/parameters.djs").ContinueWith(ShowAsyncResult);
        }

        private static void TranspileScript(in string scriptPath)
        {
            DataObject parameters = new();
            //parameters.SetValue("database", "MS_TEST");
            //parameters.SetValue("boolean", true);
            //parameters.SetValue("decimal", 1.23M);
            //parameters.SetValue("integer", 123);
            //parameters.SetValue("datetime", new DateTime(2026, 8, 1, 12, 34, 56));
            //parameters.SetValue("string", "Это текст");
            //parameters.SetValue("binary", new byte[] { 0x00, 0x00, 0x00, 0x01 });
            //parameters.SetValue("uuid", new Guid("11112222-3333-4444-5555-666677778888"));
            //parameters.SetValue("entity", new Entity(111, new Guid("22222222-3333-4444-5555-666677778888")));
            //parameters.SetValue("array", new List<string>() { "a", "b", "c" });

            if (!_host.TryGetOrCreate(in scriptPath, in parameters, out Script script, out string error))
            {
                Console.WriteLine(error); return;
            }

            QueryContext query = new(in parameters);

            List<SqlStatement> statements = script.GetStatements<SqlStatement>();

            foreach (SqlStatement statement in statements)
            {
                Console.WriteLine($"USE: {statement.Use?.Source} {statement.Dialect}");

                if (!query.TryPrepare(in statement, out DbCommand command, out error))
                {
                    Console.WriteLine($"ERROR: {error}");
                }

                Console.WriteLine($"SQL: {command.CommandText}");

                int count = 0;
                SyntaxNode input = null;
                
                foreach (DbParameter parameter in command.Parameters)
                {
                    if (count < statement.Input.Count)
                    {
                        input = statement.Input[count];
                    }

                    count++;
                    
                    if (statement.Dialect == DataSourceType.SqlServer)
                    {
                        if (parameter.DbType == System.Data.DbType.Binary)
                        {
                            string hex = Convert.ToHexString(parameter.Value as byte[]);
                            Console.WriteLine($"- {parameter.ParameterName} {{{input}}} [{parameter.DbType}] 0x{hex}");
                        }
                        else
                        {
                            Console.WriteLine($"- {parameter.ParameterName} {{{input}}} [{parameter.DbType}] {parameter.Value}");
                        }
                    }
                    else // DataSourceType.PostgreSql
                    {
                        if (parameter.DbType == System.Data.DbType.Binary)
                        {
                            string hex = Convert.ToHexString(parameter.Value as byte[]);
                            Console.WriteLine($"- ${count} {{{input}}} [{parameter.DbType}] 0x{hex}");
                        }
                        else
                        {
                            Console.WriteLine($"- ${count} {{{input}}} [{parameter.DbType}] {parameter.Value}");
                        }
                    }
                }

                Console.WriteLine("---");
            }
        }

        private static void TestIssue(int id)
        {
            string path = $"issue-{id}";

            List<string> files = _host.GetFileNames(path);

            foreach(string file in files)
            {
                //Console.WriteLine(Path.GetFileName(file));

                if (Path.GetExtension(file) == ".djs")
                {
                    string scriptPath = $"{path}/{file}";

                    _ = _host.RunAsync(scriptPath).ContinueWith(ShowAsyncResult);

                    TranspileScript(in scriptPath);
                }
            }
        }
    }
}