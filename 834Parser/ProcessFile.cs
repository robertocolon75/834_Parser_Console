using _834FileParserConsole.Models;
using _834FileParserConsole.Validators;
using AptusEdiParser;
using AptusEdiParser.Models.F834;
using AutoMapper;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Data;
using System.Data.SqlClient;

namespace _834FileParserConsole
{
    public class ProcessFile // : ConsoleAppBase
    {
        private IOptions<MyConfig>? settings;

        private readonly ILogger<ProcessFile> _logger;
        private readonly ILoggerFactory _loggerFactory;

        public ProcessFile(ILogger<ProcessFile> logger, ILoggerFactory loggerFactory)
        {
            _logger = logger;
            _loggerFactory = loggerFactory;
        }

        //public ProcessFile(Settings settings) => (this.settings) = (settings);
        private string? Conn { get; set; }

        private string? FileType { get; set; }

        //[RootCommand]
        //public  Task Run([Option("p", "Path for 834 files")] string directoryPath,[Option("cs", "ConnectionString")] string conn)
        public Task Run(string directoryPath, string conn, string fileType, bool splitProcess)
        {
            // var directoryPath = @"d:\files\834\SUS\";

            //filePath = directoryPath + @"648127_834DO_690900_20231115_01.X12";
            //ParseMe(filePath, false);
            //return;

            //Console.WriteLine("Processing files in " + directoryPath);
            //Console.WriteLine("Conn: " + conn);
            //Console.WriteLine("Press any key to continue...");
            //Console.ReadLine();
            //return Task.CompletedTask;

            Conn = conn;
            FileType = fileType;
            string[] files = Directory.GetFiles(directoryPath, "*.x12");
            bool schemaOnly = false;
            foreach (string file in files)
            {
                Console.WriteLine("Processing " + file);
                ParseMe(file, schemaOnly, splitProcess);
                if (schemaOnly) break;
            }
            return Task.CompletedTask;
            //Console.ReadLine();
        }

        private async Task ParseMe(string filePath, bool onlySchema = false, bool splitProcess = true)
        {
            try
            {
                if (onlySchema)
                {
                    SqlTableGenerator.GenerateTableScript();
                    return;
                }
                var fileInfo = new FileInfo(filePath);
                //using (IDbConnection conn = new SqlConnection(Conn))
                //{
                //    // Global.File834Id = conn.QuerySingle<long>($"Insert into File834 (Filepath,FileType) values ('{filePath}',{FileType}); SELECT SCOPE_IDENTITY();");
                //}
                FileParser F;
                ISA file;
                File834 _834;

                using (IDbConnection conn = new SqlConnection(Conn))
                {
                    _834 = new File834(filePath);
                    //_834.File834Id = Global.File834Id;
                    _834.FileType = int.Parse(FileType ?? throw new ArgumentNullException(nameof(FileType)));
                    Console.WriteLine("File834 inserted...");

                    F = new FileParser(filePath);

                    Console.WriteLine("Parsing file...");
                    file = F.ParseMe_834();

                    Console.WriteLine("Inserting File834...");

                    var existSql = @"
                            SELECT  Count(*)
                            FROM    [stg].[FunctionalGroupHeader]
                            WHERE 	1=1
                            and GSDate=@GS04
                            and GSTime=@GS05
                            and GroupControlNumber=@GS06
                            and GroupControlNumber2=@GE02";
                    var exists = conn.QueryFirstOrDefault<int>(existSql, new { file.Groups.GS04, file.Groups.GS05, file.Groups.GS06, file.Groups.GE02 });

                    if (exists > 0)
                    {
                        var getDupSql = @"
                           SELECT top(1)  b.FileName
                            FROM    [stg].[FunctionalGroupHeader] a
                            join File834 b on a.File834Id=b.File834Id
                            WHERE 	1=1
                            and GSDate=@GS04
                            and GSTime=@GS05
                            and GroupControlNumber=@GS06
                            and GroupControlNumber2=@GE02";
                        var dupFile = conn.QueryFirstOrDefault<string>(getDupSql, new { file.Groups.GS04, file.Groups.GS05, file.Groups.GS06, file.Groups.GE02 });
                        conn.Execute("Insert into dbo.ParsingException (Descr,ExceptionDate) values (@Descr,@Exceptiondate)", new { Descr = $"{filePath} already in database. Data is equal to file: {dupFile}", Exceptiondate = DateTime.Now.ToString("yyyyMMdd") });
                        Console.WriteLine($"File {filePath} already exists in db. ref {dupFile}");
                        return;
                    }
                    Global.File834Id = conn.QuerySingle<long>($"Insert into File834 (Filepath,FileType) values ('{filePath}',{FileType}); SELECT SCOPE_IDENTITY();");
                }

                //var test = file.Groups.Headers.Loop2000.Where(i => i.Loop2300s != null).Select(x => x.Loop2300s);

                //foreach (var item in test)
                //{
                //    foreach (var item2 in item)
                //    {
                //        if (item2.Loop2310s != null)
                //        {
                //            Console.WriteLine(item2.Loop2310s);
                //        }
                //        if (item2.Loop2320s != null)
                //        {
                //            Console.WriteLine(item2.Loop2320s);
                //        }
                //    }
                //}
                //JsonDumper.DumpObjectToJsonFile(file, path + "Filetest.json");
                //return;
                Console.WriteLine("Mapping file...");

                var serviceProvider = new ServiceCollection()
       .AddLogging(cfg =>
       {
           // cfg.();              // agrega logging de consola
           cfg.SetMinimumLevel(LogLevel.Debug);
       })
       .BuildServiceProvider();

                var config = new MapperConfiguration(cfg =>
                {
                    cfg.LicenseKey = @"eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzkxMzMxMjAwIiwiaWF0IjoiMTc1OTg0NzI2MyIsImFjY291bnRfaWQiOiIwMTk5YmYxMWQxYmU3YWY5YWFiNjViM2QxY2MyN2I0NCIsImN1c3RvbWVyX2lkIjoiY3RtXzAxazZ6aDRibWhyYzRzN2ZmMndmZDA4OHlyIiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.nFm18yVWtpaIUseHPbpgAhJHOTB26Q1O-T4oAh9rxqWdUx5f50eyZ5lFMuHcxoc4yXi9GWMpTYVrqcV0QoxSTAkJRXicHrhe8OtWCytzoDgmQ3lJfU81BRy0hFrcDq6zi-sQxjlds_wjOXNjpnK0m9SZMb4ohUBUPbJIWERvIB8BTgAPokUjskiZOA4UQgqM4yw1HgvIHHvdPGRlHj1MU6Wv2bHSaqD68YCZYrHqNWdD7q6w-Z8TIc9uw4sGa7oCf_Dg0k1T4cRGdJXPW3Tywb2gczlqr757s2Ognt32c_6DvR8y6UbajDVSvLJ9CM2jyU1Pj5693zPW6rFtBb2BdA";
                    cfg.AddMaps("834FileParserConsole");
                }, _loggerFactory);
                var mapper = new Mapper(config);

                file.Groups.Headers.FileEffectiveDate = new() { file.Groups.Headers.FileEffectiveDate.FirstOrDefault() };
                var bNpi = file.Groups.Headers.Loop2000
                     .Where(header => header.Loop2300s.Any(hd => hd.Loop2310s != null && hd.Loop2310s.Any(x => x.NM1.NM109 == null))).ToList();
                try
                {
                    // Remove Loop2310s where NPI is null or empty
                    // Iterate over each Loop2000 and then each Loop2300
                    //foreach (var loop2300 in file.Groups.Headers.Loop2000.SelectMany(header => header.Loop2300s))
                    //{
                    //    if (loop2300.Loop2310s != null)
                    //    {
                    //        // Debugging - Print before deleting
                    //        Console.WriteLine($"Before Deletion: {loop2300.Loop2310s.Count} Loop2310s");

                    //        // Remove Loop2310s where NPI is blank OR NM101 is P3/Y2
                    //        loop2300.Loop2310s.RemoveAll(loop2310 =>
                    //            string.IsNullOrWhiteSpace(loop2310.NM1?.NM109) ||  // Remove if NPI is null/empty
                    //            loop2310.NM1?.NM101 == "P3" ||  // Remove if NM101 is P3
                    //            loop2310.NM1?.NM101 == "Y2"    // Remove if NM101 is Y2
                    //        );

                    //        // Debugging - Print after deleting
                    //        Console.WriteLine($"After Deletion: {loop2300.Loop2310s.Count} Loop2310s");
                    //    }
                    //}
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                InterchangeControlHeader dto = mapper.Map<InterchangeControlHeader>(file);

                if (Directory.Exists(fileInfo.DirectoryName + "\\Updated") == false)
                {
                    Directory.CreateDirectory(fileInfo.DirectoryName + "\\Updated");
                }
                F.WriteMe_834(file, fileInfo.DirectoryName + "\\Updated\\" + fileInfo.Name + ".txt", false);
                Console.WriteLine("Inserting file...");
                if (splitProcess)
                {
                    var cloned834 = Edi834Normalizer.CloneAndSplitLoop2000ByLoop2300(file);
                    if (Directory.Exists(fileInfo.DirectoryName + "\\Splitted") == false)
                    {
                        Directory.CreateDirectory(fileInfo.DirectoryName + "\\Splitted");
                    }

                    F.WriteMe_834(cloned834, fileInfo.DirectoryName + "\\Splitted\\" + fileInfo.Name + ".txt", false);

                    Global.IsValidFile<InterchangeControlHeaderValidator, InterchangeControlHeader>(dto, Conn);
                    //JsonDumper.DumpObjectToJsonFile(dto, path + "Maptest.json");
                }
                var DbInserter = new DatabaseInserter(dto);
                DbInserter.Insert(Conn, _834.FileDateAndNumber);
                Console.WriteLine("File inserted...");
                using (IDbConnection conn2 = new SqlConnection(Conn))
                {
                    var totalSegmentsInserted = conn2.QuerySingle<int>("exec stg.ValidateParsing", commandType: CommandType.Text, commandTimeout: 0);
                    var totalSegmentsOnFile = dto.FGH.Headers.TransactionSegmentCount;
                    Console.WriteLine("Updating File834 Table...");
                    conn2.Execute(@"Update dbo.File834 set LastUpdateDate=@lastupdatedate
                                                        ,TotalSegmentsInserted=@totalSegmentsInserted
                                                        ,TotalSegmentsOnFile=@totalSegmentsOnFile
                                                        where File834Id=@File834Id"
                        , new { lastupdatedate = DateTime.Now, Global.File834Id, totalSegmentsInserted, totalSegmentsOnFile });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static List<_Loop2000> SplitLoop2000ByLoop2300(IEnumerable<_Loop2000> source)
        {
            return source
                .SelectMany(loop2000 =>
                {
                    var loop2300s = loop2000.Loop2300s;

                    if (loop2300s == null || loop2300s.Count == 0)
                    {
                        return new List<_Loop2000>
                        {
                    loop2000.CloneBase()
                        };
                    }

                    return loop2300s.Select(loop2300 =>
                    {
                        var copy2000 = loop2000.CloneBase();

                        copy2000.Loop2300s = new List<_Loop2300>
                        {
                    loop2300.CloneBase()
                        };

                        return copy2000;
                    });
                })
                .ToList();
        }
    }
}