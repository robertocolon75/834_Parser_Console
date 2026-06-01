namespace _834FileParserConsole.Models
{
    [Table("dbo.File834")]
    public class File834
    {
        public File834(string filepath)
        {
            FilePath = filepath;
        }

        [Key]
        public long File834Id { get; set; }

        public string FilePath { get; set; }

        public int FileType { get; set; }

        public DateTime ProcessDate { get; set; } = DateTime.Now;
        public DateTime LastUpdateDate { get; set; } = DateTime.Now;

        [Computed]
        public string FileDateAndNumber
        {
            get
            {
                string result = string.Empty;
                try
                {
                    switch (FileType)
                    {
                        case 1:
                        case 4:
                            // Extract date from the end of the file path
                            int lastBackslashIndex = FilePath.LastIndexOf('\\');
                            if (lastBackslashIndex >= 0)
                            {
                                result = FilePath.Substring(lastBackslashIndex + 1, 8);
                            }
                            break;

                        case 2:
                        // Extract date near the end of the file path before an underscore

                        case 3:
                            // Extract date from file path, starting after an underscore and backtracking 8 characters
                            int lastUnderscoreIndex = FilePath.LastIndexOf('_');
                            if (lastUnderscoreIndex >= 0)
                            {
                                string pathUpToLastUnderscore = FilePath.Substring(0, lastUnderscoreIndex);
                                result = pathUpToLastUnderscore.Substring(pathUpToLastUnderscore.Length - 8, 8);
                            }
                            break;

                        default:
                            throw new ArgumentException("Invalid file type.");
                    }

                    int lstUnderscoreIndex = FilePath.LastIndexOf('_');
                    string numberString = string.Empty;
                    if (lstUnderscoreIndex >= 0)
                    {
                        string rightPart = FilePath.Substring(lstUnderscoreIndex + 1);
                        numberString = rightPart.Substring(0, 2).TrimStart('0');
                    }
                    Global.FileDate = result;
                    return result + "|" + numberString;
                }
                catch
                {
                    // Return null if there's any issue with parsing
                    return "";
                }

                // If no condition matches, return null
                return "";
            }
        }
    }
}