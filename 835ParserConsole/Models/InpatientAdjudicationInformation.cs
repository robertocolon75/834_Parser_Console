using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(MIA))]
    [Table("stg.InpatientAdjudicationInformation")]
    [IncludeInTypeMapping]
    public class InpatientAdjudicationInformation : Base
    {
        [Key]
        [Ignore]
        public long InpatientAdjudicationInformationId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }

        [SourceMember(nameof(MIA.MIA01))]
        public string Quantity { get; set; }

        [SourceMember(nameof(MIA.MIA02))]
        public string MonetoryAmount { get; set; }

        [SourceMember(nameof(MIA.MIA03))]
        public string Quantity2 { get; set; }

        [SourceMember(nameof(MIA.MIA04))]
        public string MonetoryAmount2 { get; set; }

        [SourceMember(nameof(MIA.MIA05))]
        public string ReferenceIdentification { get; set; }

        [SourceMember(nameof(MIA.MIA06))]
        public string MonetaryAmount3 { get; set; }

        [SourceMember(nameof(MIA.MIA07))]
        public string NonetaryAmount4 { get; set; }

        [SourceMember(nameof(MIA.MIA08))]
        public string MonetaryAmount5 { get; set; }

        [SourceMember(nameof(MIA.MIA09))]
        public string MonetaryAmount6 { get; set; }

        [SourceMember(nameof(MIA.MIA10))]
        public string MonetaryAmount7 { get; set; }

        [SourceMember(nameof(MIA.MIA11))]
        public string MonetaryAmount8 { get; set; }

        [SourceMember(nameof(MIA.MIA12))]
        public string MonetaryAmount9 { get; set; }

        [SourceMember(nameof(MIA.MIA13))]
        public string MonetaryAmount10 { get; set; }

        [SourceMember(nameof(MIA.MIA14))]
        public string MonetaryAmount11 { get; set; }

        [SourceMember(nameof(MIA.MIA15))]
        public string Quantity3 { get; set; }

        [SourceMember(nameof(MIA.MIA16))]
        public string MonetaryAmount12 { get; set; }

        [SourceMember(nameof(MIA.MIA17))]
        public string MonetaryAmount13 { get; set; }

        [SourceMember(nameof(MIA.MIA18))]
        public string MonetaryAmount14 { get; set; }

        [SourceMember(nameof(MIA.MIA19))]
        public string MonetaryAmount15 { get; set; }

        [SourceMember(nameof(MIA.MIA20))]
        public string ReferenceIdentification2 { get; set; }

        [SourceMember(nameof(MIA.MIA21))]
        public string ReferenceIdentification3 { get; set; }

        [SourceMember(nameof(MIA.MIA22))]
        public string ReferenceIdentification4 { get; set; }

        [SourceMember(nameof(MIA.MIA23))]
        public string ReferenceIdentification5 { get; set; }

        [SourceMember(nameof(MIA.MIA24))]
        public string MonetaryAmount16 { get; set; }
    }
}