using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(MOA))]
    [Table("stg.OutpatientAdjudicationInformation")]
    [IncludeInTypeMapping]
    public class OutpatientAdjudicationInformation : Base
    {
        [Key]
        [Ignore]
        public long OutpatientAdjudicationInformationId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }

        [SourceMember(nameof(MOA.MOA01))]
        public string PercentageAsstring { get; set; }

        [SourceMember(nameof(MOA.MOA02))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(MOA.MOA03))]
        public string ReferenceIdentification { get; set; }

        [SourceMember(nameof(MOA.MOA04))]
        public string ReferenceIdentification2 { get; set; }

        [SourceMember(nameof(MOA.MOA05))]
        public string ReferenceIdentification3 { get; set; }

        [SourceMember(nameof(MOA.MOA06))]
        public string ReferenceIdentification4 { get; set; }

        [SourceMember(nameof(MOA.MOA07))]
        public string ReferenceIdentification5 { get; set; }

        [SourceMember(nameof(MOA.MOA08))]
        public string MonetaryAmount2 { get; set; }

        [SourceMember(nameof(MOA.MOA09))]
        public string MonetaryAmount3 { get; set; }
    }
}