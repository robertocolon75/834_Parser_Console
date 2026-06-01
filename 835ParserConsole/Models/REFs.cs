using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(REF))]
    public class REFBase : Base
    {
        [SourceMember(nameof(REF.REF01))]
        public string ReferenceIdentificationQualifier { get; set; }

        [SourceMember(nameof(REF.REF02))]
        public string ReferenceIdentification { get; set; }
    }

    [Table("stg.HeaderRef")]
    [IncludeInTypeMapping]
    public class HeaderRef : REFBase
    {
        [Key]
        [Ignore]
        public long HeaderRefId { get; set; }

        [Ignore]
        public long InterchangeControlHeaderId { get; set; }
    }

    [Table("stg.TransactionEntityRef")]
    [IncludeInTypeMapping]
    public class TransactionEntityRef : REFBase
    {
        [Key]
        [Ignore]
        public long TransactionEntityRefId { get; set; }

        [Ignore]
        public long TransactionEntityId { get; set; }
    }

    [Table("stg.ClaimPaymentRef")]
    [IncludeInTypeMapping]
    public class ClaimPaymentRef : REFBase
    {
        [Key]
        [Ignore]
        public long ClaimPaymentRefId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }
    }

    [Table("stg.ClaimServicePaymentRef")]
    [IncludeInTypeMapping]
    public class ClaimServicePaymentRef : REFBase
    {
        [Key]
        [Ignore]
        public long ClaimServicePaymentRefId { get; set; }

        [Ignore]
        public long ClaimServicePaymentId { get; set; }
    }
}