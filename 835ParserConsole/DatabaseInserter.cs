using _835ParserConsole.Models;
using Dapper.Contrib.Extensions;
using System.Data;
using System.Data.SqlClient;

namespace _835ParserConsole
{
    public class DatabaseInserter
    {
        public DatabaseInserter(InterchangeControlHeader file835)
        {
            _File835 = file835;
        }

        private InterchangeControlHeader _File835 { get; set; }

        public void Insert(string Conn)
        {
            try
            {
                using IDbConnection conn = new SqlConnection(Conn);

                var InterchangeControlHeaderId = conn.Insert(_File835);
                _File835.GH.InterchangeControlHeaderId = InterchangeControlHeaderId;
                var GroupHeaderId = conn.Insert(_File835.GH);
                var headerId = conn.Insert(_File835.GH.Headers);
                //BPR
                if (_File835.GH.Headers.FinancialInformation != null)
                {
                    _File835.GH.Headers.FinancialInformation.InterchangeControlHeaderId = headerId;
                    conn.Insert(_File835.GH.Headers.FinancialInformation);
                }
                //TRN
                if (_File835.GH.Headers.ReassociationTraceNumber != null)
                {
                    _File835.GH.Headers.ReassociationTraceNumber.InterchangeControlHeaderId = headerId;
                    conn.Insert(_File835.GH.Headers.ReassociationTraceNumber);
                }
                //CUR
                if (_File835.GH.Headers.ForeignCurrency != null)
                {
                    _File835.GH.Headers.ForeignCurrency.InterchangeControlHeaderId = headerId;
                    conn.Insert(_File835.GH.Headers.ForeignCurrency);
                }
                //REF
                if (_File835.GH.Headers.HeaderRefs != null)
                {
                    _File835.GH.Headers.HeaderRefs.ForEach(refId =>
                    {
                        refId.InterchangeControlHeaderId = headerId;
                        conn.Insert(refId);
                    });
                }
                //DTM
                if (_File835.GH.Headers.ProductionDate != null)
                {
                    _File835.GH.Headers.ProductionDate.InterchangeControlHeaderId = headerId;
                    conn.Insert(_File835.GH.Headers.ProductionDate);
                }

                //Loop1000
                _File835.GH.Headers.Loop1000.ForEach(loop =>
                {
                    loop.GroupHeaderId = headerId;
                    var loopAId = conn.Insert(loop);

                    if (loop.EntityN3 != null)
                    {
                        loop.EntityN3.TransactionEntityId = loopAId;
                        conn.Insert(loop.EntityN3);
                    }
                    if (loop.EntityN4 != null)
                    {
                        loop.EntityN4.TransactionEntityId = loopAId;
                        conn.Insert(loop.EntityN4);
                    }
                    if (loop.EntityRefs != null)
                    {
                        loop.EntityRefs.ForEach(ent =>
                        {
                            ent.TransactionEntityId = loopAId;
                            conn.Insert(ent);
                        });
                    }

                    if (loop.TransactionEntityPers != null)
                    {
                        loop.TransactionEntityPers.ForEach(ent =>
                        {
                            ent.TransactionEntityId = loopAId;
                            conn.Insert(ent);
                        });
                    }
                    if (loop.RemittanceDeliveryMethod != null)
                    {
                        loop.RemittanceDeliveryMethod.TransactionEntityId = loopAId;
                        conn.Insert(loop.RemittanceDeliveryMethod);
                    }
                });

                //Loop2000

                _File835.GH.Headers.Loop2000.ForEach(item =>
                {
                    item.GroupHeaderId = headerId;
                    var headerLoopId = conn.Insert(item);

                    if (item.ProviderSummaryInformation != null)
                    {
                        item.ProviderSummaryInformation.HeaderLoopId = headerLoopId;
                        conn.Insert(item.ProviderSummaryInformation);
                    }

                    if (item.ProviderSupplementalSummaryInformation != null)
                    {
                        item.ProviderSupplementalSummaryInformation.HeaderLoopId = headerLoopId;
                        conn.Insert(item.ProviderSupplementalSummaryInformation);
                    }

                    //CAS
                    if (item.ClaimPayments != null)
                    {
                        long claimPaymentId = 0;
                        item.ClaimPayments.ForEach(claim =>
                        {
                            claim.HeaderLoopId = headerLoopId;
                            claimPaymentId = conn.Insert(claim);

                            //CAS
                            claim.ClaimAdjustments.ForEach(adj =>
                            {
                                adj.ClaimPaymentId = claimPaymentId;
                                conn.Insert(adj);
                            });

                            //NM1
                            if (claim.Entities != null)
                            {
                                claim.Entities.ForEach(ent =>
                                {
                                    ent.ClaimPaymentId = claimPaymentId;
                                    conn.Insert(ent);
                                });
                            }

                            //MIA
                            if (claim.InpatientAdjudicationInformation != null)
                            {
                                claim.InpatientAdjudicationInformation.ClaimPaymentId = claimPaymentId;
                                conn.Insert(claim.InpatientAdjudicationInformation);
                            }

                            //MOA
                            if (claim.OutpatientAdjudicationInformation != null)
                            {
                                claim.OutpatientAdjudicationInformation.ClaimPaymentId = claimPaymentId;
                                conn.Insert(claim.OutpatientAdjudicationInformation);
                            }

                            //REF
                            if (claim.ClaimPaymentRefs != null)
                            {
                                claim.ClaimPaymentRefs.ForEach(refId =>
                                {
                                    refId.ClaimPaymentId = claimPaymentId;
                                    conn.Insert(refId);
                                });
                            }

                            //DMT
                            if (claim.ClaimPaymentDates != null)
                            {
                                claim.ClaimPaymentDates.ForEach(date =>
                                {
                                    date.ClaimPaymentId = claimPaymentId;
                                    conn.Insert(date);
                                });
                            }

                            //PER
                            if (claim.ClaimContactInformation != null)
                            {
                                claim.ClaimContactInformation.ForEach(contact =>
                                {
                                    contact.ClaimPaymentId = claimPaymentId;
                                    conn.Insert(contact);
                                });
                            }

                            //AMT
                            if (claim.ClaimPaymentAmount != null)
                            {
                                claim.ClaimPaymentAmount.ForEach(amt =>
                                {
                                    amt.ClaimPaymentId = claimPaymentId;
                                    conn.Insert(amt);
                                });
                            }

                            //QTY
                            if (claim.ClaimPaymentQuantity != null)
                            {
                                claim.ClaimPaymentQuantity.ForEach(qty =>
                                {
                                    qty.ClaimPaymentId = claimPaymentId;
                                    conn.Insert(qty);
                                });
                            }

                            //Loop2110
                            if (claim.ClaimServicePayments != null)
                            {
                                claim.ClaimServicePayments.ForEach(service =>
                                {
                                    long claimServicePaymentId = 0;
                                    if (service != null)
                                    {
                                        service.ClaimPaymentId = claimPaymentId;
                                        claimServicePaymentId = conn.Insert(service);
                                    }

                                    //DTM
                                    if (service.ClaimServicePaymentDates != null)
                                    {
                                        service.ClaimServicePaymentDates.ForEach(date =>
                                        {
                                            date.ClaimServicePaymentId = claimServicePaymentId;
                                            conn.Insert(date);
                                        });
                                    }

                                    //CAS
                                    if (service.ClaimServiceAdjustments != null)
                                    {
                                        service.ClaimServiceAdjustments.ForEach(adj =>
                                        {
                                            adj.ClaimServicePaymentId = claimServicePaymentId;
                                            conn.Insert(adj);
                                        });
                                    }
                                    //REF
                                    if (service.ClaimServicePaymentRefs != null)
                                    {
                                        service.ClaimServicePaymentRefs.ForEach(refId =>
                                        {
                                            refId.ClaimServicePaymentId = claimServicePaymentId;
                                            conn.Insert(refId);
                                        });
                                    }

                                    //AMT
                                    if (service.ServiceSupplementalAmount != null)
                                    {
                                        service.ServiceSupplementalAmount.ForEach(amt =>
                                        {
                                            amt.ClaimServicePaymentId = claimServicePaymentId;
                                            conn.Insert(amt);
                                        });
                                    }

                                    //QTY
                                    if (service.ServiceSupplementalQuantity != null)
                                    {
                                        service.ServiceSupplementalQuantity.ForEach(qty =>
                                        {
                                            qty.ClaimServicePaymentId = claimServicePaymentId;
                                            conn.Insert(qty);
                                        });
                                    }

                                    //LQ
                                    if (service.HealthCareRemarkCodes != null)
                                    {
                                        service.HealthCareRemarkCodes.ForEach(remark =>
                                        {
                                            remark.ClaimServicePaymentId = claimServicePaymentId;
                                            conn.Insert(remark);
                                        });
                                    }
                                });
                            }
                        });
                    }
                });

                //PLB
                if (_File835.GH.Headers.ProviderAdjustments != null)
                {
                    _File835.GH.Headers.ProviderAdjustments.ForEach(adj =>
                    {
                        adj.HeaderId = headerId;
                        conn.Insert(adj);
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }
    }
}