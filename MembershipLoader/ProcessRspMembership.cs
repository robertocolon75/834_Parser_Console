using AptusEdiParser.Helpers;
using AptusEdiParser.Models.Rsp;
using Dapper;
using System.Data.SqlClient;

namespace MembershipLoader
{
    public class ProcessRspMembership
    {
        public Task Run(string connectionString, string fileType)
        {
            using var conn = new SqlConnection(connectionString);
            var memDictionary = new Dictionary<int, Member>();
            var prvDictionary = new Dictionary<string, Provider>();
            var pmgDictionary = new Dictionary<string, PMG>();
            // var members = conn.Query<Member>("GetResponseCurrentMembership", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 300).ToList();
            var mem = conn.Query<Member, Provider, PMG, Coverage, MemberAddress, ProviderAddress, PmgAddress, Member>("GetResponseCurrentMembership", (member, prv, pmg, cov, mad, pad, pmd) =>
            {
                if (!memDictionary.TryGetValue(member.StgMemberId, out Member Entry))
                {
                    Entry = member;
                    Entry.Providers = new();
                    Entry.PMGs = new();

                    Entry.Coverage = new();
                    Entry.Addresses = new();
                    memDictionary.Add(Entry.StgMemberId, Entry);
                }
                if (!prvDictionary.TryGetValue(Entry.StgMemberId.ToString() + prv.Npi, out Provider myPrv))
                {
                    myPrv = prv;
                    myPrv.Address = new();
                    prvDictionary.Add(Entry.StgMemberId.ToString() + myPrv.Npi, myPrv);
                }
                if (!pmgDictionary.TryGetValue(Entry.StgMemberId.ToString() + prv.Npi, out PMG myPmg))
                {
                    myPmg = pmg;
                    myPmg.Address = new();
                    pmgDictionary.Add(Entry.StgMemberId.ToString() + myPrv.Npi, myPmg);
                }

                if (cov.HealthCoverageId != 0 && !Entry.Coverage.Any(x => x.HealthCoverageId == cov.HealthCoverageId)) Entry.Coverage.Add(cov);
                if (mad.AddressLine1 != null && !Entry.Addresses.Any(x => x.MemberProviderNameId == mad.MemberProviderNameId)) Entry.Addresses.Add(mad);
                if (pad.AddressLine1 != null && !myPrv.Address.Any(x => x.MemberProviderNameId == pad.MemberProviderNameId)) myPrv.Address.Add(pad);
                if (pmd.AddressLine1 != null && !myPmg.Address.Any(x => x.MemberProviderNameId == pmd.MemberProviderNameId)) myPmg.Address.Add(pmd);

                if (myPrv.IdentifierCode != null && !Entry.Providers.Any(x => x.Npi == myPrv.Npi)) Entry.Providers.Add(myPrv);
                if (myPmg.IdentifierCode != null && !Entry.PMGs.Any(x => x.Npi == myPmg.Npi)) Entry.PMGs.Add(myPmg);
                //Entry.PMGs = Entry.PMGs.Distinct().ToList();
                return Entry;
            }, splitOn: "Split1,Split2,Split3,Split4,Split5,Split6", commandType: System.Data.CommandType.StoredProcedure, commandTimeout: 600);

            var members = mem.Distinct().ToList();
            var bi = new RspBulkInserter();
            bi.InsertMember(connectionString, members);

            return Task.CompletedTask;
            //Console.ReadLine();
        }
    }
}