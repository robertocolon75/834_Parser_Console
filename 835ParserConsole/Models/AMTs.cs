using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(AMT))]
    public class AMTs : Base
    {
        [SourceMember(nameof(AMT.AMT01))]
        public string AmountQualifierCode { get; set; }

        [SourceMember(nameof(AMT.AMT02))]
        public string MonetaryAmount { get; set; }
    }

    [Table("stg.ClaimPaymentAmt")]
    [IncludeInTypeMapping]
    public class ClaimPaymentAmount : AMTs
    {
        [Key]
        [Ignore]
        public long ClaimPaymentAmtId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }
    }

    [Table("stg.ClaimServicePaymentAmt")]
    [IncludeInTypeMapping]
    public class ClaimServicePaymentAmount : AMTs
    {
        [Key]
        [Ignore]
        public long ClaimServicePaymentAmtId { get; set; }

        [Ignore]
        public long ClaimServicePaymentId { get; set; }
    }
}