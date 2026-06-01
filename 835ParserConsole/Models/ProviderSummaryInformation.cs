using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(TS3))]
    [Table("stg.ProviderSummaryInformation")]
    [IncludeInTypeMapping]
    public class ProviderSummaryInformation : Base
    {
        [Key]
        [Ignore]
        public long ProviderSummaryInformationId { get; set; }

        [Ignore]
        public long HeaderLoopId { get; set; }

        [SourceMember(nameof(TS3.TS301))]
        public string ReferenceIdentification { get; set; }

        [SourceMember(nameof(TS3.TS302))]
        public string FacilityCodeValue { get; set; }

        [SourceMember(nameof(TS3.TS303))]
        public string FiscalDate { get; set; }

        [SourceMember(nameof(TS3.TS304))]
        public string Quantity { get; set; }

        [SourceMember(nameof(TS3.TS305))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(TS3.TS315))]
        public string MonetaryAmount2 { get; set; }

        [SourceMember(nameof(TS3.TS317))]
        public string MonetaryAmount3 { get; set; }

        [SourceMember(nameof(TS3.TS318))]
        public string MonetaryAmount4 { get; set; }

        [SourceMember(nameof(TS3.TS320))]
        public string MonetaryAmount5 { get; set; }

        [SourceMember(nameof(TS3.TS321))]
        public string MonetaryAmount6 { get; set; }

        [SourceMember(nameof(TS3.TS322))]
        public string MonetaryAmount7 { get; set; }

        [SourceMember(nameof(TS3.TS323))]
        public string MonetaryAmount8 { get; set; }

        [SourceMember(nameof(TS3.TS324))]
        public string MonetaryAmount9 { get; set; }
    }
}