using System.Text.RegularExpressions;

namespace MembershipLoader
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string path = null;
            string connectionString = null;
            string fileType = null;

            string commandLine = string.Join(" ", args);
            string pattern = @"-cs\s+'([^']*)'\s+-f\s+(\d)";

            Match match = Regex.Match(commandLine, pattern);

            if (match.Success)
            {
                connectionString = match.Groups[1].Value;
                fileType = match.Groups[2].Value;

                var app = new ProcessDlyMembership();
                app.Run(connectionString, fileType);
            }
            else
            {
                Console.WriteLine("Invalid command-line arguments.");
                return;
            }
        }
    }
}