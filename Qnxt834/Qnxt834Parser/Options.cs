using CommandLine;

namespace Qnxt834Parser
{
    public class Options
    {
        public Options()
        {
        }

        [Option('v', "verbose", Required = false, HelpText = "Set output to verbose messages.")]
        public bool Verbose { get; set; }

        [Option('c', "connstring", Required = true, HelpText = "Database Connection String")]
        public string ConnectionString { get; set; }

        [Option('s', "sourcedir", Required = true, HelpText = "Source Directory")]
        public string SourceDirectory { get; set; }

        [Option('t', "targetdir", Required = true, HelpText = "Target Directory")]
        public string TargetDirectory { get; set; }

        [Option('f', "file", Required = true, HelpText = "Select FileType (1=Change) (24=Cancel)")]
        public int FileType { get; set; }
    }
}