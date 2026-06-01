using _835ParserConsole.Models;
using AptusEdiParser;
using AutoMapper;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace _835ParserConsole
{
    public class ProcessFile // : ConsoleAppBase
    {
        //private IOptions<MyConfig> settings;

        public ProcessFile()
        {
        }

        //public ProcessFile(Settings settings) => (this.settings) = (settings);
        private string Conn { get; set; }

        private string ConnX { get; set; }

        private string FileType { get; set; }

        public void Merge835Files(string[] filePaths, string outputPath, int fileType)
        {
            if (filePaths == null || filePaths.Length == 0)
            {
                throw new ArgumentException("File paths are required.", nameof(filePaths));
            }

            List<string> allLines = new List<string>();
            var footer = new List<string>();

            bool isFirstFile = true;

            foreach (var filePath in filePaths)
            {
                var tmp = File.ReadAllLines(filePath);
                List<string> lines = new();

                try
                {
                    lines = tmp[0].Split('~').ToList();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    goto Proximo;
                }

                // Assuming ISA marks the start and IEA marks the end of an 835 file
                int startIndex = lines.FindIndex(line => line.StartsWith("ISA"));
                int endIndex = lines.FindLastIndex(line => line.StartsWith("IEA"));

                if (startIndex == -1 || endIndex == -1 || endIndex <= startIndex)
                {
                    throw new InvalidOperationException($"Invalid file format: {filePath}");
                }

                // Handle header and footer segments for each file
                if (isFirstFile)
                {
                    // For the first file, take everything including header and trailer
                    allLines.AddRange(lines.GetRange(startIndex, (endIndex - startIndex) - 1));
                    isFirstFile = false;
                    footer.AddRange(lines.GetRange(endIndex - 1, 2));
                }
                else
                {
                    // For subsequent files, skip the header and trailer
                    allLines.AddRange(lines.GetRange(startIndex + 2, (endIndex - startIndex) - 3));
                }
            Proximo:;
            }
            allLines.AddRange(footer);
            if (fileType == 2)
            {
                var ctn = allLines.Count(x => x.StartsWith("ST*"));
                var n1Line = allLines.First(x => x.StartsWith("N1*PR"));
                int n1Index = allLines.IndexOf(n1Line);
                allLines[n1Index] = "N1*PR*PLAN DE SALUD MENONITA VITAL";
            }
            //Change Footer
            var ct = allLines.Count(x => x.StartsWith("ST*"));
            var geLine = allLines.First(x => x.StartsWith("GE*"));
            int index = allLines.IndexOf(geLine);
            allLines[index] = allLines[index].Replace("*1*", $"*{ct}*");

            var test = string.Join("~", allLines.Select(s => s));
            test = test + "~";
            // Write the merged content to a new file
            File.WriteAllText(outputPath, test);
        }

        //[RootCommand]
        //public  Task Run([Option("p", "Path for 834 files")] string directoryPath,[Option("cs", "ConnectionString")] string conn)
        public Task Run(Options options)
        {
            Conn = options.ConnectionString;
            ConnX = options.NetXConnectionString;
            //if(options.SourceDirectory.)
            string[] files = Directory.GetFiles(options.SourceDirectory, "*.edi");
            List<string> newfiles = new List<string>();
            bool schemaOnly = false;
            bool? insertInDB = options.InsertInDb;
            bool? mergeFilesOnly = options.MergeFilesOnly;
            string mergedFilename = options.FileType == 1 ? "PSMCom_835ConsCom_" : "PSMMed_835ConsMed_";

            string targetDir = options.TargetDirectory; //Path.Combine(directoryPath, "Processed");

            if ((bool)mergeFilesOnly)
            {
                Merge835Files(files, options.MergedDirectory + $"\\{mergedFilename}{DateTime.Now.ToString("yyyyMMdd")}.835", options.FileType);
                return Task.CompletedTask;
            }
            foreach (string file in files)
            {
                Console.WriteLine("Processing " + file);
                var a = ParseMe(file, options.TargetDirectory, schemaOnly, (bool)insertInDB, options.FileType);
                if (schemaOnly) break;
                newfiles.Add(a);
            }

            Merge835Files(newfiles.ToArray(), options.MergedDirectory + $"\\{mergedFilename}{DateTime.Now.ToString("yyyyMMdd")}.835", options.FileType);

            return Task.CompletedTask;

            //Console.ReadLine();
        }

        private string GetCPL12(string claimNumber)
        {
            var sql = @"SELECT top (1)
                                --clm.claimnumber, clm.SUBMITTERCLAIMNUMBER,
                                volume
                            FROM    clm.CLMCLAIMS clm
                            join clm.clmrepricingdetail cdt on cdt.claimnumber= clm.claimnumber and VOLUMETYPE='drg weight'
                            WHERE 	1=1
                            and 	SUBMITTERCLAIMNUMBER=@claimNumber
                            ORDER BY cast(clm.claimnumber as bigint) desc";

            using (IDbConnection connection = new SqlConnection(ConnX))
            {
                try
                {
                    var res = connection.QuerySingleOrDefault<string>(sql, new { claimNumber });
                    if (res == null) return "1.0";
                    return res;
                }
                catch (Exception)
                {
                    return "1.0";
                    //throw;
                }
            }
        }

        private string ParseMe(string filePath, string targetDir, bool onlySchema = false, bool insertInDB = true, int fileType = 1)
        {
            string newFilename = "";
            try
            {
                if (onlySchema)
                {
                    SqlTableGenerator.GenerateTableScript();
                    return "";
                }
                var _835 = new File835(filePath);
                FileInfo fileInfo = new FileInfo(filePath);

                // Get the file's creation date
                DateTime FileDate = fileInfo.LastWriteTime;

                if (insertInDB)
                {
                    Console.WriteLine("Inserting File835...");
                    using (IDbConnection conn = new SqlConnection(Conn))
                    {
                        Global.File835Id = conn.QuerySingle<long>($"Insert into File835 (Filepath,FileDate) values ('{filePath}',@FileDate); SELECT SCOPE_IDENTITY();", new { FileDate });
                        _835.File835Id = Global.File835Id;
                    }
                    Console.WriteLine("File835 inserted...");
                }

                var F = new FileParser(filePath);
                Console.WriteLine("Parsing file...");
                var file = F.ParseMe_835();

                if (fileType == 2) file.Groups.Headers.Loop1000.ForEach(x =>
                {
                    if (x.N101 == "PR") x.N102 = "PLAN DE SALUD MENONITA VITAL";
                });

                var dip = file.Groups.Headers.TRN.TRN02;

                if (file.Groups.Headers.PLB != null) file.Groups.Headers.PLB.ForEach(x =>
                {
                    try
                    {
                        string FirstReplacement = "FB:BUC0001";
                        string SecondReplacement = $"FB:{dip}";

                        // Orden importa: aquí defines qué es "primero" y "segundo"
                        var plbSlots = new List<(Func<string?> Get, Action<string> Set, string Name)>
{
//(() => x.PLB01, v => x.PLB01 = v, "PLB01"),
(() => x.PLB03, v => x.PLB03 = v, "PLB03"),
(() => x.PLB05, v => x.PLB05 = v, "PLB05"),
(() => x.PLB07, v => x.PLB07 = v, "PLB07"),
(() => x.PLB09, v => x.PLB09 = v, "PLB09"),
(() => x.PLB11, v => x.PLB11 = v, "PLB11"),
(() => x.PLB13, v => x.PLB13 = v, "PLB13"),
};

                        // Encuentra los FB (ignorando NULL automáticamente porque (Get() == "FB") no matchea NULL)
                        var fbSlots = plbSlots
                        .Where(s => s.Get() == "FB")
                        .ToList();

                        // Regla: si hay 2 FB, cambia el primero y el segundo; si hay 1 o 0, no hagas nada.
                        if (fbSlots.Count == 2)
                        {
                            fbSlots[0].Set(FirstReplacement);
                            fbSlots[1].Set(SecondReplacement);
                        }
                        // if (x.PLB04 != null) x.PLB04 = x.PLB04.ToMyDecimal();
                        //if (x.PLB05 != null && x.PLB07 != null)
                        //{
                        //    if (x.PLB05.Contains("FB")) x.PLB05 = $"{x.PLB05}:BUC0001";
                        //    //  if (x.PLB07.Contains(":")) x.PLB07 = $"{x.PLB07}{dip}";
                        //    if (x.PLB07.Contains("FB")) x.PLB07 = $"{x.PLB07}:{dip}";
                        //}
                        //  if (x.PLB05 != null && x.PLB07 == null &&!x.PLB05.Contains(":"))  x.PLB05 = $"{x.PLB07}:BUC0001";
                        // if (x.PLB06 != null) x.PLB06 = x.PLB06.ToMyDecimal();
                        // if (x.PLB07 != null && !x.PLB07.Contains(":")) x.PLB07 = $"{x.PLB07}:{dip}";
                        // if (x.PLB08 != null) x.PLB08 = x.PLB08.ToMyDecimal();
                        // if (x.PLB09 != null && !x.PLB09.Contains(":")) x.PLB09 = $"{x.PLB09}:{dip}";
                        //  if (x.PLB10 != null) x.PLB10 = x.PLB10.ToMyDecimal();
                        // if (x.PLB11 != null && !x.PLB11.Contains(":")) x.PLB11 = $"{x.PLB11}:{dip}";
                        //  if (x.PLB12 != null) x.PLB12 = x.PLB12.ToMyDecimal();
                        // if (x.PLB13 != null && !x.PLB13.Contains(":")) x.PLB13 = $"{x.PLB13}:{dip}";
                        // if (x.PLB14 != null) x.PLB14 = x.PLB14.ToMyDecimal();
                        //  if (x.PLB15 != null) x.PLB05 = $"FB:{dip}";
                    }
                    catch (Exception) { }
                });

                if (fileType == 2) file.Groups.Headers.Loop2000.ForEach(x =>
                {
                    foreach (var c in x.Loop2100)
                    {
                        if (!string.IsNullOrWhiteSpace(c.CLP11) && string.IsNullOrWhiteSpace(c.CLP12))
                        {
                            var testClm = GetCPL12(c.CLP07);
                            c.CLP12 = testClm;
                        }
                    }
                    foreach (var c in x.Loop2100)
                    {
                        Console.WriteLine(c.CLP12 ?? "");
                    }

                    var a = x.Loop2100.SelectMany(p => p.Loop2110).ToList();
                    a.ForEach(v =>
                    {
                        try
                        {
                            // if (v.SVC02 != null) v.SVC02 = v.SVC02.ToMyDecimal();
                            // if (v.SVC03 != null) v.SVC03 = v.SVC03.ToMyDecimal();
                            v.SVC04 = null;
                            v.SVC05 = null;
                            v.SVC06 = null;
                            v.SVC07 = null;
                        }
                        catch (Exception) { }
                    });
                });

                //Replace ReceiverId
                file.ISA08 = "660610220      ";
                file.ISA16 = ":";

                string originalDirectory = Path.GetDirectoryName(filePath);
                string fileName = Path.GetFileName(filePath);

                // Modify the directory path as needed
                string newDirectory = targetDir;// Path.Combine(originalDirectory, "Processed");
                newFilename = Path.Combine(newDirectory, fileName);

                F.WriteMe_835(file, newFilename, true);

                if (!insertInDB)
                {
                    return newFilename;
                }
                Console.WriteLine("Mapping file...");
                var config = new MapperConfiguration(cfg => cfg.AddMaps("835ParserConsole"));
                var mapper = new Mapper(config);
                InterchangeControlHeader dto;
                try
                {
                    dto = mapper.Map<InterchangeControlHeader>(file);
                }
                catch (Exception ex)
                {
                    throw;
                }

                //Global.IsValidFile<InterchangeControlHeaderValidator, InterchangeControlHeader>(dto, Conn);

                //JsonDumper.DumpObjectToJsonFile(dto, path + "Maptest.json");
                Console.WriteLine("Inserting file...");
                var DbInserter = new DatabaseInserter(dto);
                DbInserter.Insert(Conn);
                Console.WriteLine("File inserted...");
                using (IDbConnection conn2 = new SqlConnection(Conn))
                {
                    var totalSegmentsInserted = conn2.QuerySingle<int>("exec stg.ValidateParsing", commandType: CommandType.Text);
                    var totalSegmentsOnFile = dto.GH.Headers.TransactionSegmentCount;
                    Console.WriteLine("Updating File835 Table...");
                    conn2.Execute(@"Update dbo.File835 set LastUpdateDate=@lastupdatedate
                                                        ,TotalSegmentsInserted=@totalSegmentsInserted
                                                        ,TotalSegmentsOnFile=@totalSegmentsOnFile

                                                        where File835Id=@File835Id"
                        , new { lastupdatedate = DateTime.Now, Global.File835Id, totalSegmentsInserted, totalSegmentsOnFile });
                }
                return newFilename;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return "";
            }

            //  return newFilename;
        }
    }
}