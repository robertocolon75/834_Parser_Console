using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(PER))]
    public class PERs : Base
    {
        [SourceMember(nameof(PER.PER01))]
        public string ContactFunctionCode { get; set; }

        [SourceMember(nameof(PER.PER03))]
        public string CommunicationNumberQualifier { get; set; }

        [SourceMember(nameof(PER.PER04))]
        public string CommunicationNumber { get; set; }
    }

    [Table("stg.TransactionEntityPer")]
    [IncludeInTypeMapping]
    public class TransactionEntityPer : PERs
    {
        [Key]
        [Ignore]
        public long TransactionEntityPerId { get; set; }

        [Ignore]
        public long TransactionEntityId { get; set; }
    }

    [Table("stg.ClaimPaymentPer")]
    [IncludeInTypeMapping]
    public class ClaimPaymentPer : PERs
    {
        [Key]
        [Ignore]
        public long ClaimPaymentPerId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }
    }
}