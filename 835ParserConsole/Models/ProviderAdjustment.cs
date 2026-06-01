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
    [AutoMap(typeof(PLB))]
    [Table("stg.ProviderAdjustment")]
    [IncludeInTypeMapping]
    public class ProviderAdjustment : Base
    {
        [Key]
        [Ignore]
        public long ProviderAdjustmentId { get; set; }

        [Ignore]
        public long HeaderId { get; set; }

        [SourceMember(nameof(PLB.PLB01))]
        public string ReferenceIdentifier { get; set; }

        [SourceMember(nameof(PLB.PLB02))]
        public string AdjustmentDate { get; set; }

        [SourceMember(nameof(PLB.PLB03))]
        public string AdjustmentIdentifier { get; set; }

        [SourceMember(nameof(PLB.PLB04))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(PLB.PLB05))]
        public string AdjustmentIdentifier2 { get; set; }

        [SourceMember(nameof(PLB.PLB06))]
        public string MonetaryAmount2 { get; set; }

        [SourceMember(nameof(PLB.PLB07))]
        public string AdjustmentIdentifier3 { get; set; }

        [SourceMember(nameof(PLB.PLB08))]
        public string MonetaryAmount3 { get; set; }

        [SourceMember(nameof(PLB.PLB09))]
        public string AdjustmentIdentifier4 { get; set; }

        [SourceMember(nameof(PLB.PLB10))]
        public string MonetaryAmount4 { get; set; }

        [SourceMember(nameof(PLB.PLB11))]
        public string AdjustmentIdentifier5 { get; set; }

        [SourceMember(nameof(PLB.PLB12))]
        public string MonetaryAmount5 { get; set; }

        [SourceMember(nameof(PLB.PLB13))]
        public string AdjustmentIdentifier6 { get; set; }

        [SourceMember(nameof(PLB.PLB14))]
        public string MonetaryAmount6 { get; set; }
    }
}