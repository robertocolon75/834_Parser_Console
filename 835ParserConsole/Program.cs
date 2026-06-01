using CommandLine;

namespace _835ParserConsole
{
    internal class Program
    {
        private static string _connectionString;
        private static Options _options;

        private static void Main(string[] args)
        {
            // var _options = ParseArguments(args);
            Parser.Default.ParseArguments<Options>(args)
              .WithParsed<Options>(o =>
              {
                  _options = o;
                  // _connectionString = o.ConnectionString.Replace("'", "");
                  //o.SourceDirectory = o.SourceDirectory.Replace("'", "");
                  //o.TargetDirectory = o.TargetDirectory.Replace("'", "");
                  //o.MergedDirectory = o.MergedDirectory.Replace("'", "");

                  Console.WriteLine(o.SourceDirectory);
                  Console.WriteLine(o.TargetDirectory);
                  Console.WriteLine(o.MergedDirectory);
                  Console.WriteLine(o.ConnectionString);
                  Console.WriteLine(o.FileType);
                  Console.WriteLine(o.InsertInDb);
                  Console.WriteLine(o.MergeFilesOnly);
                  Console.WriteLine(o.NetXConnectionString);
              });

            //string path = null;
            //string connectionString = null;

            //string commandLine = string.Join(" ", args);
            //string pattern = @"-p\s+'([^']*)'\s+-cs\s+'([^']*)'";

            //Match match = Regex.Match(commandLine, pattern);

            //if (match.Success)
            //{
            //    path = match.Groups[1].Value;
            //    connectionString = match.Groups[2].Value;

            //Console.WriteLine($"Path: {path}");
            //Console.WriteLine($"Connection String: {connectionString}");
            var app = new ProcessFile();
            app.Run(_options);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid command-line arguments.");
            //    return;
            //}
        }

        private static Options ParseArguments(string[] args)
        {
            var arguments = new Options();
            var argumentDictionary = new Dictionary<string, Action<string>>
        {
            { "-s", value => arguments.SourceDirectory = value },
            { "-t", value => arguments.TargetDirectory = value },
            { "-m", value => arguments.MergedDirectory = value },
            { "-c", value => arguments.ConnectionString = value },
            { "-f", value => arguments.FileType = int.Parse(value) }
        };

            for (int i = 0; i < args.Length; i++)
            {
                if (argumentDictionary.TryGetValue(args[i], out var setter))
                {
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                    {
                        setter(args[i + 1]);
                        i++;
                    }
                    else
                    {
                        Console.WriteLine($"Argument value missing for {args[i]}");
                        return null;
                    }
                }
                else
                {
                    Console.WriteLine($"Unknown argument: {args[i]}");
                    return null;
                }
            }

            return arguments;
        }

        private static string[] ReplaceAllInArray(string[] array, string oldValue, string newValue)
        {
            return Array.ConvertAll(array, s => s.Replace(oldValue, newValue));
        }
    }
}