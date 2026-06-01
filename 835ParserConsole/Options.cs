using CommandLine;

namespace _835ParserConsole
{
    public class Options
    {
        [Option('v', "verbose", Required = false, HelpText = "Set output to verbose messages.")]
        public bool Verbose { get; set; }

        [Option('c', "connstring", Required = false, HelpText = "Database Connection String")]
        public string ConnectionString { get; set; }

        [Option('s', "sourcedir", Required = false, HelpText = "Source Directory. Do not include the trailing \\")]
        public string SourceDirectory { get; set; }

        [Option('t', "targetdir", Required = false, HelpText = "Target Directory. Do not include the trailing \\")]
        public string TargetDirectory { get; set; }

        [Option('m', "mergeddir", Required = false, HelpText = "Merged File Directory. Do not include the trailing \\")]
        public string MergedDirectory { get; set; }

        [Option('f', "file", Required = false, Default = 1, HelpText = "Select FileType (1=Commercial) (2=Medicaid)")]
        public int FileType { get; set; }

        [Option('o', "mergefilesonly", Required = false, Default = false, HelpText = "Set true if only Merged File is needed")]
        public bool? MergeFilesOnly { get; set; }

        [Option('i', "insertindatabase", Required = false, Default = true, HelpText = "Set to false if you need to skip SQL insert")]
        public bool? InsertInDb { get; set; }

        [Option('x', "networkx", Required = false, HelpText = "NetworkX Connection String")]
        public string NetXConnectionString { get; set; }
    }
}