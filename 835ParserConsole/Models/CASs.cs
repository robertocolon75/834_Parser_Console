using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(CAS))]
    public class CASs : Base
    {
        //public long ClaimPaymentId { get; set; }

        [SourceMember(nameof(CAS.CAS01))]
        public string ClaimAdjustmentGroupCode { get; set; }

        [SourceMember(nameof(CAS.CAS02))]
        public string ClaimAdjustmentReasonCode { get; set; }

        [SourceMember(nameof(CAS.CAS03))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(CAS.CAS04))]
        public string Quantity { get; set; }

        [SourceMember(nameof(CAS.CAS05))]
        public string ClaimAdjustmentReasonCode2 { get; set; }

        [SourceMember(nameof(CAS.CAS06))]
        public string MonetaryAmount2 { get; set; }

        [SourceMember(nameof(CAS.CAS07))]
        public string Quantity2 { get; set; }

        [SourceMember(nameof(CAS.CAS08))]
        public string ClaimAdjustmentReasonCode3 { get; set; }

        [SourceMember(nameof(CAS.CAS09))]
        public string MonetaryAmount3 { get; set; }

        [SourceMember(nameof(CAS.CAS10))]
        public string Quantity3 { get; set; }

        [SourceMember(nameof(CAS.CAS11))]
        public string ClaimAdjustmentReasonCode4 { get; set; }

        [SourceMember(nameof(CAS.CAS12))]
        public string MonetaryAmount4 { get; set; }

        [SourceMember(nameof(CAS.CAS13))]
        public string Quantity4 { get; set; }

        [SourceMember(nameof(CAS.CAS14))]
        public string ClaimAdjustmentReasonCode5 { get; set; }

        [SourceMember(nameof(CAS.CAS15))]
        public string MonetaryAmount5 { get; set; }

        [SourceMember(nameof(CAS.CAS16))]
        public string Quantity5 { get; set; }

        [SourceMember(nameof(CAS.CAS17))]
        public string ClaimAdjustmentReasonCode6 { get; set; }

        [SourceMember(nameof(CAS.CAS18))]
        public string MonetaryAmount6 { get; set; }

        [SourceMember(nameof(CAS.CAS19))]
        public string Quantity6 { get; set; }
    }

    [Table("stg.ClaimPaymentAdjustment")]
    [IncludeInTypeMapping]
    public class ClaimAdjustment : CASs
    {
        [Key]
        [Ignore]
        public long ClaimPaymentAdjustmentId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }
    }

    [Table("stg.ClaimServicePaymentAdjustment")]
    [IncludeInTypeMapping]
    public class ClaimServicePaymentAdjustment : CASs
    {
        [Key]
        [Ignore]
        public long ClaimServiceAdjustmentId { get; set; }

        [Ignore]
        public long ClaimServicePaymentId { get; set; }
    }
}