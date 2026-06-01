using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(DTM))]
    public class DTMs : Base
    {
        [SourceMember(nameof(DTM.DTM01))]
        public string DateTimeQualifier { get; set; }

        [SourceMember(nameof(DTM.DTM02))]
        public string DateValue { get; set; }
    }

    [Table("stg.HeaderDate")]
    [IncludeInTypeMapping]
    public class HeaderDate : DTMs
    {
        [Key]
        [Ignore]
        public long HeaderDateId { get; set; }

        [Ignore]
        public long InterchangeControlHeaderId { get; set; }
    }

    [Table("stg.ClaimPaymentDate")]
    [IncludeInTypeMapping]
    public class ClaimPaymentDate : DTMs
    {
        [Key]
        [Ignore]
        public long ClaimPaymentDateId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }
    }

    [Table("stg.ClaimServicePaymentDate")]
    [IncludeInTypeMapping]
    public class ClaimServicePaymentDate : DTMs
    {
        [Key]
        [Ignore]
        public long ClaimServicePaymentDateId { get; set; }

        [Ignore]
        public long ClaimServicePaymentId { get; set; }
    }
}