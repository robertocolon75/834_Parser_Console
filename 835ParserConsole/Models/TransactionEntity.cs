using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(Loop1000))]
    [Table("stg.TransactionEntity")]
    [IncludeInTypeMapping]
    public class TransactionEntity : Base
    {
        [Key]
        [Ignore]
        public long TransactionEntityId { get; set; }

        [Ignore]
        public long GroupHeaderId { get; set; }

        [SourceMember(nameof(Loop1000.N101))]
        public string EntityIdentifierCode { get; set; }

        [SourceMember(nameof(Loop1000.N102))]
        public string EntityName { get; set; }

        [SourceMember(nameof(Loop1000.N103))]
        public string IdCodeQualifier { get; set; }

        [SourceMember(nameof(Loop1000.N104))]
        public string IdCode { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop1000.N3))]
        public TransactionEntityN3 EntityN3 { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop1000.N4))]
        public TransactionEntityN4 EntityN4 { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop1000.REF))]
        public List<TransactionEntityRef> EntityRefs { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop1000.PER))]
        public List<TransactionEntityPer> TransactionEntityPers { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop1000.RDM))]
        public RemmitanceDeliveryMethod RemittanceDeliveryMethod { get; set; }
    }
}