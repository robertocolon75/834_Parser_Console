using AptusEdiParser;
using AptusEdiParser.Models.QNXT_834;
using CommandLine;
using Dapper;
using System.Data.SqlClient;
using System.Text;

namespace Qnxt834Parser
{
    internal class Program
    {
        private static string _connectionString;//Server=tcp:107.191.242.82,11001; Initial Catalog=PLANDATA_DEV;User Id=PSMETLNPRD;password=ZMYS2zmys6#

        private static void Main(string[] args)
        {
            // Parse(@"D:\files\834\wilson\test\", @"D:\files\834\wilson\test\output", "*_001.X12", SqlQueries.changeSql, FileType.Change);
            // Parse(@"D:\files\834\wilson\test\", @"D:\files\834\wilson\test\output", "*_024.X12", SqlQueries.cancelSql, FileType.Cancel);

            bool verbose = true;
            Parser.Default.ParseArguments<Options>(args)
                  .WithParsed<Options>(o =>
                  {
                      if (!Directory.Exists(o.TargetDirectory))
                      {
                          Directory.CreateDirectory(o.TargetDirectory);
                      }
                      verbose = o.Verbose;
                      _connectionString = o.ConnectionString;
                      Console.WriteLine(o.SourceDirectory);
                      Console.WriteLine(o.TargetDirectory);
                      Console.WriteLine(o.ConnectionString);
                      Console.WriteLine(o.FileType);
                      var filter = o.FileType switch
                      {
                          1 => "*_001_*.X12",
                          24 => "*_024_*.X12",
                          21 => "*_021_*.X12",
                          _ => "*_001_*.X12",
                      };
                      var tipo = o.FileType switch
                      {
                          1 => FileType.Change,
                          24 => FileType.Cancel,
                          21 => FileType.Addition,
                          _ => FileType.Change
                      };
                      var sql = o.FileType == 1 ? SqlQueries.changeSql : SqlQueries.cancelSql;
                      Parse(o.SourceDirectory, o.TargetDirectory, "*_001_*.X12", SqlQueries.changeSql, FileType.Change);
                      Parse(o.SourceDirectory, o.TargetDirectory, "*_024_*.X12", SqlQueries.cancelSql, FileType.Cancel);
                      Parse(o.SourceDirectory, o.TargetDirectory, "*_021_*.X12", SqlQueries.cancelSql, FileType.Addition);
                  });
            Console.WriteLine(verbose);
        }

        public enum FileType
        {
            Change = 1,
            Cancel = 24,
            Addition = 21
        }

        public static void Parse(string filepath, string destfilepath, string filter, string sql, FileType fileType)
        {
            string[] changeFiles = Directory.GetFiles(filepath, filter);

            // Loop changes
            foreach (string file in changeFiles)
            {
                var sb = new StringBuilder();
                var fileName = Path.Combine(destfilepath, Path.GetFileName(file));
                // var fileName2 =  @"E:\Files\834\Updated\1040953_834DO_690900_20250123_01_001_01.X12.txt"; //Grande

                var exceptionFile = Path.Combine(destfilepath, Path.GetFileNameWithoutExtension(file) + "_exeptions.txt");
                var exception834 = Path.Combine(destfilepath, Path.GetFileNameWithoutExtension(file) + "_exeptions.x12");
                var exceptionXT = Path.Combine(destfilepath, Path.GetFileNameWithoutExtension(file) + "_XT.x12");
                var a = new FileParser(file);
                var qnxtMainFile = a.ParseMe_834_Qnxt();
                var qnxtExceptionFile = qnxtMainFile.DeepCopy();//
                var qnxtXTExceptionFile = qnxtMainFile.DeepCopy();//

                qnxtMainFile.ISA16 = ":";
                qnxtExceptionFile.ISA16 = ":";
                qnxtXTExceptionFile.ISA16 = ":";

                List<ST> insWithHD;
                List<ST> insWithXT;

                try
                {
                    // Remove Loop2310s where NPI is null or empty
                    // Iterate over each Loop2000 and then each Loop2300
                    //foreach (var header in qnxtMainFile.Groups.Headers) // Iterate over each header
                    //{
                    //    foreach (var loop2300 in header.Loop2000.SelectMany(loop2000 => loop2000.Loop2300s)) // Select Loop2300s
                    //    {
                    //        if (loop2300.Loop2310s != null)
                    //        {
                    //            // Debugging: Print before deletion
                    //            //  Console.WriteLine($"Before Deletion: {loop2300.Loop2310s.Count} Loop2310s");

                    //            // Remove Loop2310s where NPI is null/empty OR NM101 is P3/Y2
                    //            loop2300.Loop2310s.RemoveAll(loop2310 =>
                    //                string.IsNullOrWhiteSpace(loop2310.NM1?.NM109) || // Remove if NPI is blank
                    //                loop2310.NM1?.NM101 == "P3" || // Remove if NM101 is "P3"
                    //                loop2310.NM1?.NM101 == "Y2"    // Remove if NM101 is "Y2"
                    //            );

                    //            // Debugging: Print after deletion
                    //            // Console.WriteLine($"After Deletion: {loop2300.Loop2310s.Count} Loop2310s");
                    //        }
                    //    }
                    //}

                    foreach (var header in qnxtMainFile.Groups.Headers) // Iterate over each header
                    {
                        foreach (var loop2300 in header.Loop2000.SelectMany(loop2000 => loop2000.Loop2300s)) // Select Loop2300s
                        {
                            if (loop2300.Loop2310s != null)
                            {
                                foreach (var loop2310 in loop2300.Loop2310s)
                                {
                                    if (loop2310.NM1 != null)
                                    {
                                        if (loop2310.NM1.NM101 == "P3" && loop2310.NM1.NM109 == null)
                                        {
                                            loop2310.NM1.NM109 = "9999999123"; // Set NPI for P3
                                        }
                                        else if (loop2310.NM1.NM101 == "Y2" && loop2310.NM1.NM109 == null)
                                        {
                                            loop2310.NM1.NM109 = "9999991234"; // Set NPI for Y2
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (fileType == FileType.Addition) goto Escribeme;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                if (fileType == FileType.Change)
                {
                    insWithHD = qnxtMainFile.Groups.Headers
                      .Where(header => header.Loop2000.Any(hd => hd.Loop2300s != null && hd.Loop2300s.Any(x => x.HD04 != null && x.HD04.Contains("100D")))).ToList();
                }
                else
                {
                    insWithHD = qnxtMainFile.Groups.Headers
                      .Where(header => header.Loop2000.Any(hd => hd.INS04 != "XT"))
                      .Where(header => header.Loop2000.Any(hd => hd.Loop2300s != null && hd.Loop2300s.Any(x => x.HD01 != null && x.HD01.Contains("024"))))
                      .ToList();

                    insWithXT = qnxtMainFile.Groups.Headers
                     .Where(header => header.Loop2000.Any(hd => hd.INS04 == "XT"))
                     .Where(header => header.Loop2000.Any(hd => hd.Loop2300s != null && hd.Loop2300s.Any(x => x.HD01 != null && x.HD01.Contains("024"))))
                     .ToList();

                    insWithXT.ForEach(x =>
                    {
                        //x.Loop2000.ForEach(loop =>
                        //{
                        //    loop.Loop2300s[0].DTP.Where(x => x.DTP01 == "348").First().DTP03 = "20240723";
                        //    loop.Loop2300s[0].DTP.Where(x => x.DTP01 == "349").First().DTP03 = "20240723";
                        //});
                        qnxtXTExceptionFile.Groups.Headers.Add(x);
                        // qnxtMainFile.Groups.Headers.Remove(x);
                    });
                    if (insWithXT.Any()) a.WriteMe_834(qnxtXTExceptionFile, exceptionXT, true);
                }

                insWithHD.ForEach(x =>
                {
                    using var conn = new SqlConnection(_connectionString);

                    x.Loop2000.ForEach(loop =>
                    {
                        dynamic member;
                        var isAlternate = false;
                        if (fileType == FileType.Change)
                        {
                            member = conn.QuerySingleOrDefault(sql, new { mpi = loop.REF.REF02 });
                        }
                        else
                        {
                            string npi;
                            try
                            {
                                npi = loop.Loop2300s.Where(d => d.Loop2310s != null && d.Loop2310s.Any(x => x.NM1.NM101 == "P3"))
                                                           .SelectMany(f => f.Loop2310s)?.FirstOrDefault(x => x.NM1.NM101 == "P3").NM1.NM109 ?? "";
                            }
                            catch (Exception ex)
                            {
                                npi = "";
                            }

                            //if (loop.REF.REF02 == "0080000951547")
                            //{
                            //    Console.WriteLine("0080000951547");
                            //}

                            member = conn.QuerySingleOrDefault(sql, new { mpi = loop.REF.REF02, npi });
                            //if (loop.REF.REF02 == "0080012524464")
                            //{
                            //    Console.WriteLine("0080012524464");
                            //}
                            if (member == null)
                            {
                                isAlternate = true;
                                member = conn.QuerySingleOrDefault(SqlQueries.alternateCancelSql, new { mpi = loop.REF.REF02 });
                            }
                        }

                        if (member == null) goto Proximo;

                        x.Sponsor.N104 = member.UnivId;
                        loop.Loop2300s[0].HD04 = member.RateCode;
                        if (isAlternate) loop.Loop2300s[0].DTP.Where(x => x.DTP01 == "348").First().DTP03 = member.EnrollEffectiveDate;

                        if (fileType == FileType.Change)
                        {
                            loop.Loop2300s[0].DTP.Where(x => x.DTP01 == "348").First().DTP03 = member.EnrollEffectiveDate;
                            loop.Loop2300s[0].DTP.Where(x => x.DTP01 == "349").First().DTP03 = member.EnrollTerminationDate;
                        }

                        loop.SupplementalREF.FirstOrDefault(item => item.REF01 == "1L").REF02 = member.PolicyNum.Trim();
                    //var sup = loop.SupplementalREF.FirstOrDefault(item => item.REF01 == "1L");
                    //if (sup != null) sup.REF02 = member.PolicyNum.Trim();

                    Proximo:;
                        if (member == null)
                        {
                            Console.WriteLine($"{fileType.ToString()} Member: {loop.REF.REF02} not found!");
                            sb.AppendLine($"Member: {loop.REF.REF02} not found!");
                            qnxtExceptionFile.Groups.Headers.Add(x);
                            //  qnxtMainFile.Groups.Headers.Remove(x); Removed by W.Curbelo request 20240723
                        }
                    });
                });
            Escribeme:
                if (!string.IsNullOrWhiteSpace(sb.ToString())) File.WriteAllText(exceptionFile, sb.ToString());
                a.WriteMe_834(qnxtMainFile, fileName, false);
                if (qnxtExceptionFile.Groups.Headers.Any()) a.WriteMe_834(qnxtExceptionFile, exception834, true);
            }
        }
    }
}