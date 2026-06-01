using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(TS2))]
    [Table("stg.ProviderSupplementalSummaryInformation")]
    [IncludeInTypeMapping]
    public class ProviderSupplementalSummaryInformation : Base
    {
        [Key]
        [Ignore]
        public long ProviderSupplementalSummaryInformationId { get; set; }

        [Ignore]
        public long HeaderLoopId { get; set; }

        [SourceMember(nameof(TS2.TS201))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(TS2.TS202))]
        public string MonetaryAmount2 { get; set; }

        [SourceMember(nameof(TS2.TS203))]
        public string MonetaryAmount3 { get; set; }

        [SourceMember(nameof(TS2.TS204))]
        public string MonetaryAmount4 { get; set; }

        [SourceMember(nameof(TS2.TS205))]
        public string MonetaryAmount5 { get; set; }

        [SourceMember(nameof(TS2.TS206))]
        public string MonetaryAmount6 { get; set; }

        [SourceMember(nameof(TS2.TS207))]
        public string Quantity { get; set; }

        [SourceMember(nameof(TS2.TS208))]
        public string MonetaryAmount7 { get; set; }

        [SourceMember(nameof(TS2.TS209))]
        public string MonetaryAmount8 { get; set; }

        [SourceMember(nameof(TS2.TS210))]
        public string Quantity2 { get; set; }

        [SourceMember(nameof(TS2.TS211))]
        public string Quantity3 { get; set; }

        [SourceMember(nameof(TS2.TS212))]
        public string Quantity4 { get; set; }

        [SourceMember(nameof(TS2.TS213))]
        public string Quantity5 { get; set; }

        [SourceMember(nameof(TS2.TS214))]
        public string Quantity6 { get; set; }

        [SourceMember(nameof(TS2.TS215))]
        public string MonetaryAmount9 { get; set; }

        [SourceMember(nameof(TS2.TS216))]
        public string Quantity7 { get; set; }

        [SourceMember(nameof(TS2.TS217))]
        public string MonetaryAmount10 { get; set; }

        [SourceMember(nameof(TS2.TS218))]
        public string MonetaryAmount11 { get; set; }

        [SourceMember(nameof(TS2.TS219))]
        public string MonetaryAmount12 { get; set; }
    }
}