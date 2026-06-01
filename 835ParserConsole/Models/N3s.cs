using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(N3))]
    public class N3s : Base
    {
        [SourceMember(nameof(N3.N301))]
        public string AddressInformation1 { get; set; }

        [SourceMember(nameof(N3.N302))]
        public string AddressInformation2 { get; set; }
    }

    [Table("stg.TransactionEntityN3")]
    [IncludeInTypeMapping]
    public class TransactionEntityN3 : N3s
    {
        [Key]
        [Ignore]
        public long TransactionEntityN3Id { get; set; }

        [Ignore]
        public long TransactionEntityId { get; set; }
    }
}