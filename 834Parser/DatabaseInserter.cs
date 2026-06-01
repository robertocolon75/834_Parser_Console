using System.Data;
using System.Data.SqlClient;

namespace _834FileParserConsole.Models
{
    public class DatabaseInserter
    {
        public DatabaseInserter(InterchangeControlHeader file834)
        {
            _File834 = file834;
        }

        private InterchangeControlHeader _File834 { get; set; }

        public void Insert(string Conn, string FileDateAndNumber)
        {
            try
            {
                using IDbConnection conn = new SqlConnection(Conn);

                //conn.Insert(_File834);
                conn.Insert(_File834.FGH, commandTimeout: 0);
                var headerId = conn.Insert(_File834.FGH.Headers, commandTimeout: 0);
                _File834.FGH.Headers.FileEffectiveDate.ForEach(i => { i.HeaderId = headerId; });
                _File834.FGH.Headers.Sponsor.ParentId = headerId;
                _File834.FGH.Headers.Payer.ParentId = headerId;
                conn.Insert(_File834.FGH.Headers.FileEffectiveDate, commandTimeout: 0);
                conn.Insert(_File834.FGH.Headers.Sponsor, commandTimeout: 0);
                conn.Insert(_File834.FGH.Headers.Payer, commandTimeout: 0);

                //Loop2000
                foreach (var loop2000 in _File834.FGH.Headers.Loop2000)
                {
                    var memberKey = $"{loop2000.INS.Mpi}|{FileDateAndNumber}|{loop2000.INS.MaintenanceTypeCode}|{loop2000.MaintenanceReasonCode}|{_File834.File834Id}";
                    var ins = loop2000.INS;
                    ins.MemberKey = memberKey;

                    conn.Insert(ins, commandTimeout: 0);
                    //if (loop2000.REF != null)
                    //{
                    //loop2000.REF.MemberId = mpi;
                    // conn.Insert(loop2000.REF);
                    loop2000.SupplementalREF.ForEach(item =>
                    {
                        item.MemberKey = memberKey;
                        //   item.ParentMemberId = memberId;
                        conn.Insert(item, commandTimeout: 0);
                    });
                    //}

                    loop2000.DTP.ForEach(item =>
                    {
                        item.MemberKey = memberKey;
                        conn.Insert(item, commandTimeout: 0);
                    });
                    //conn.Insert(loop2000.DTP);

                    foreach (var loop2100 in loop2000.Loop2100s)
                    {
                        loop2100.MemberProviderName.MemberKey = memberKey;
                        var mpn = loop2100.MemberProviderName;
                        mpn.MemberKey = memberKey;
                        var memprvId = conn.Insert(mpn, commandTimeout: 0);
                        if (loop2100.PER != null)
                        {
                            //loop2100.PER.MemberProviderNameId = memprvId;
                            loop2100.PER.MemberKey = memberKey;
                            conn.Insert(loop2100.PER, commandTimeout: 0);
                        }
                        if (loop2100.N3 != null)
                        {
                            //loop2100.N3.MemberProviderNameId = memprvId;
                            loop2100.N3.MemberKey = memberKey;
                            loop2100.N3.IdentifierCode = mpn.IdentifierCode;
                            conn.Insert(loop2100.N3, commandTimeout: 0);
                        }
                        if (loop2100.N4 != null)
                        {
                            loop2100.N4.MemberKey = memberKey;
                            loop2100.N4.IdentifierCode = mpn.IdentifierCode;

                            //loop2100.N4.MemberProviderNameId = memprvId;
                            conn.Insert(loop2100.N4, commandTimeout: 0);
                        }
                        if (loop2100.DMG != null)
                        {
                            loop2100.DMG.MemberKey = memberKey;
                            loop2100.DMG.NormalizeRepetitions();
                            //loop2100.DMG.MemberProviderNameId = memprvId;
                            conn.Insert(loop2100.DMG);
                        }
                        loop2100.AMT.ForEach(item => { item.MemberKey = memberKey;/* item.MemberProviderNameId = memprvId;*/ conn.Insert(item, commandTimeout: 0); });
                        loop2100.LUI.ForEach(item => { item.MemberKey = memberKey; /*item.MemberProviderNameId = memprvId;*/ conn.Insert(item, commandTimeout: 0); });
                    }

                    foreach (var loop2300 in loop2000.Loop2300s)
                    {
                        var hd = loop2300.HealthCoverage;
                        hd.MemberKey = memberKey;
                        var hdid = conn.Insert(hd, commandTimeout: 0);
                        loop2300.HealthCoverageDates.ForEach(item => { item.MemberKey = memberKey; item.HealthCoverageId = hdid; conn.Insert(item, commandTimeout: 0); });

                        //2310
                        foreach (var loop2310 in loop2300.Loop2310s)
                        {
                            long memprvId = 0;
                            var npi = "";

                            if (loop2310.NM1 != null)
                            {
                                loop2310.NM1.MemberKey = memberKey;
                                npi = loop2310.NM1.Identifier;
                                loop2310.NM1.Npi = loop2310.NM1.Identifier;
                                memprvId = conn.Insert(loop2310.NM1, commandTimeout: 0);
                            }

                            if (loop2310.N3 != null)
                            {
                                // loop2310.N3.MemberProviderNameId = memprvId;
                                // loop2310.N3.Mpi = mpi;
                                loop2310.N3.IdentifierCode = loop2310.NM1?.IdentifierCode ?? "";

                                loop2310.N3.MemberKey = memberKey;
                                loop2310.N3.Npi = npi;
                                conn.Insert(loop2310.N3, commandTimeout: 0);
                            }
                            if (loop2310.N4 != null)
                            {
                                //loop2310.N4.MemberProviderNameId = memprvId;
                                //loop2310.N4.Mpi = mpi;
                                loop2310.N4.IdentifierCode = loop2310.NM1?.IdentifierCode ?? "";

                                loop2310.N4.MemberKey = memberKey;
                                loop2310.N4.Npi = npi;
                                conn.Insert(loop2310.N4, commandTimeout: 0);
                            }
                            loop2310.PER.ForEach(item => { item.MemberKey = memberKey; item.Npi = npi; /*item.MemberProviderNameId = memprvId;*/ conn.Insert(item, commandTimeout: 0); });

                            if (loop2310.PLA != null)
                            {
                                // loop2310.PLA.MemberProviderNameId = memprvId;
                                loop2310.PLA.MemberKey = memberKey;
                                loop2310.PLA.Npi = npi;
                                conn.Insert(loop2310.PLA, commandTimeout: 0);
                            }
                        }

                        loop2300.Loop2320s.ForEach(item =>
                        {
                            item.COB.MemberKey = memberKey;
                            var cob = item.COB;
                            cob.MemberKey = memberKey;
                            var cobId = conn.Insert(cob, commandTimeout: 0);
                            item.DPT.ForEach(dpt => { dpt.MemberKey = memberKey; dpt.CoordinationOfBenefitsId = cobId; conn.Insert(dpt, commandTimeout: 0); });
                            item.Loop2330s.ForEach(loop2330 =>
                            {
                                var toInsert = loop2330.NM1;
                                toInsert.MemberKey = memberKey;
                                toInsert.CoordinationOfBenefitsId = cobId;

                                loop2330.CoordinationOfBenefitsId = cobId;
                                var cobRefId = conn.Insert(toInsert, commandTimeout: 0);
                                if (loop2330.N3 != null)
                                {
                                    var n3ToInsert = loop2330.N3;
                                    n3ToInsert.MemberKey = memberKey;
                                    n3ToInsert.CoordinationOfBenefitsRefId = cobRefId;
                                    conn.Insert(n3ToInsert, commandTimeout: 0);
                                }
                                if (loop2330.N4 != null)
                                {
                                    var n4ToInsert = loop2330.N4;
                                    n4ToInsert.MemberKey = memberKey;
                                    n4ToInsert.CoordinationOfBenefitsRefId = cobRefId;
                                    conn.Insert(n4ToInsert, commandTimeout: 0);
                                }
                            });
                        });
                    }

                    //2320
                    //foreach (var loop2320 in loop2000.Loop2320s)
                    //{
                    //    //loop2320.COB.MemberId = memberId;
                    //    var cob = loop2320.COB;
                    //    cob.MemberId = memberId;
                    //    var cobId = conn.Insert(cob);

                    //    // loop2320.REF.ForEach(item => { item.CoordinationOfBenefitsId = cobId; conn.Insert(item); });
                    //    loop2320.DPT.ForEach(item => { item.CoordinationOfBenefitsId = cobId; conn.Insert(item); });
                    //    //2330
                    //    loop2320.Loop2330s.ForEach(item =>
                    //    {
                    //        item.CoordinationOfBenefitsId = cobId;
                    //        var cobRefId = conn.Insert(item.NM1);
                    //        if (item.N3 != null)
                    //        {
                    //            item.N3.CoordinationOfBenefitsRefId = cobRefId;
                    //            conn.Insert(item.N3);
                    //        }
                    //        if (item.N4 != null)
                    //        {
                    //            item.N4.CoordinationOfBenefitsRefId = cobRefId;
                    //            conn.Insert(item.N4);
                    //        }
                    //    });
                    //}
                    //TODO: MAP new 2320

                    foreach (var loop2700 in loop2000.loop2700s)
                    {
                        var n1 = loop2700.N1;
                        n1.MemberKey = memberKey;
                        var n1Id = conn.Insert(n1, commandTimeout: 0);
                        if (loop2700.REF != null)
                        {
                            var n1ToInsert = loop2700.REF;
                            n1ToInsert.SponsorPayerId = n1Id;
                            n1ToInsert.MemberKey = memberKey;

                            conn.Insert(loop2700.REF, commandTimeout: 0);
                        }
                        if (loop2700.DTP != null)
                        {
                            loop2700.DTP.SponsorPayerId = n1Id;
                            loop2700.DTP.MemberKey = memberKey;
                            conn.Insert(loop2700.DTP, commandTimeout: 0);
                        }
                    }
                }

                //File834.FGH.File834Id = file834Id;
                //FGH.Headers.File834Id = file834Id;
                //conn.Insert(FGH.Headers);
                //FGH.Headers.Payer.File834Id = file834Id;
                //FGH.Headers.Sponsor.File834Id = file834Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}