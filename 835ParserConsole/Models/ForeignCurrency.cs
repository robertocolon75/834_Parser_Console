using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(CUR))]
    [Table("stg.ForeignCurrency")]
    [IncludeInTypeMapping]
    public class ForeignCurrency : Base
    {
        [Key]
        [Ignore]
        public long ForeignCurrencyId { get; set; }

        [Ignore]
        public long InterchangeControlHeaderId { get; set; }

        [SourceMember(nameof(CUR.CUR01))]
        public string EntityIdentifierCode { get; set; }

        [SourceMember(nameof(CUR.CUR02))]
        public string CurrencyCode { get; set; }
    }
}