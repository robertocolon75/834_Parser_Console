using AptusEdiParser;
using AptusEdiParser.Helpers;
using AptusEdiParser.Models.Dly;
using Dapper;
using System.Data.SqlClient;

namespace MembershipLoader
{
    public class ProcessDlyMembership
    {
        public Task Run(string connectionString, string fileType)
        {
            using var conn = new SqlConnection(connectionString);
            var memDictionary = new Dictionary<string, Member>();
            var prvDictionary = new Dictionary<string, Provider>();
            var hcvDictionary = new Dictionary<string, Member>();
            var cobDictionary = new Dictionary<string, CoordinationOfBenefits>();
            // var members = conn.Query<Member>("GetResponseCurrentMembership", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 300).ToList();
            var mem = conn.Query<Member, MemberAddress, Member>("USP_dly_GetCurrentMembership", (member, mad) =>
            {
                var memberKey = $"{member.MemberKey}|{member.File834Id.ToString()}|{member.MaintenanceTypeCode}";
                if (!memDictionary.TryGetValue(memberKey, out Member Entry))
                {
                    Entry = member;
                    Entry.MemberAddress = new();
                    memDictionary.Add(memberKey, Entry);
                }

                if (mad.AddressLine1 != null) Entry.MemberAddress.Add(mad);
                return Entry;
            }, splitOn: "Split", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 600);

            var members = mem.Distinct().ToList();
            members.ForEach(mem =>
            {
                var prv = conn.Query<Provider, ProviderAddress, Provider>("USP_Dly_GetCurrentProviderPmg", (provider, pad) =>
                {
                    var compId = provider.Npi + provider.MemberKey + provider.File834Id.ToString();
                    if (!prvDictionary.TryGetValue(compId, out Provider ProviderEntry))
                    {
                        ProviderEntry = provider;

                        prvDictionary.Add(compId, ProviderEntry);
                    }

                    if (pad.AddressLine1 != null) ProviderEntry.ProviderAddresses.Add(pad);
                    return ProviderEntry;
                }, splitOn: "Split", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 600);

                mem.Providers = prv.Where(prv => prv.IdentifierCode == "P3").Distinct().ToList();
                var tmp = prv.Where(prv => prv.IdentifierCode == "Y2").Distinct().ToList();
                var pmgs = new List<Pmg>();
                foreach (var p in tmp)
                {
                    var a = p.ConvertProviderToPMG();
                    pmgs.Add(a);
                }
                mem.Pmgs = pmgs;

                conn.Execute("USP_dly_GetCurrentHealthCoverage", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 600);

                mem.Enrollment = conn.Query<Enrollment>("Select * from nmr.Enrollment").ToList();
                mem.Coverage = conn.Query<Coverage>("Select * from nmr.Coverage").ToList();
                mem.RateCell = conn.Query<RateCellTable>("Select * from nmr.RateCell").ToList();

                var COB = conn.Query<CoordinationOfBenefits, CoordinationOfBenefitsAddress, CoordinationOfBenefits>("USP_dly_GetCurrentCoordinationOfBenefits", (cob, cad) =>
                {
                    var memberKey = cob.MemberKey + cob.File834Id.ToString();
                    if (!cobDictionary.TryGetValue(memberKey, out CoordinationOfBenefits Entry))
                    {
                        Entry = cob;
                        cobDictionary.Add(memberKey, Entry);
                    }

                    if (cad.AddressLine1 != null) Entry.CoordinationOfBenefitsAddresses.Add(cad);
                    return Entry;
                }, splitOn: "Split", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 600);

                var cob = COB.Distinct().ToList();
                mem.CoordinationOfBenefits = cob;
            });

            var bi = new DlyBulkInsert();
            bi.InsertMember(connectionString, members);

            return Task.CompletedTask;
            //Console.ReadLine();
        }
    }
}