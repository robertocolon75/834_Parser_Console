using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [Table("dbo.File834")]
    public class File835
    {
        public File835(string filepath)
        {
            FilePath = filepath;
        }

        [Key]
        public long File835Id { get; set; }

        public string FilePath { get; set; }

        public DateTime FileDate { get; set; }
        public DateTime ProcessDate { get; set; } = DateTime.Now;
        public DateTime LastUpdateDate { get; set; } = DateTime.Now;
    }
}