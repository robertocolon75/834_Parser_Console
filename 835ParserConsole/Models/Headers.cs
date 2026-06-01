using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(ST))]
    [Table("stg.Header")]
    [IncludeInTypeMapping]
    public class Headers : Base
    {
        [Ignore]
        [Key]
        public long HeaderId { get; set; }

        [Ignore]
        public long InterchangeControlHeaderId { get; set; }

        [SourceMember(nameof(ST.ST01))]
        public string TransactionSetIdentifierCode { get; set; }

        [SourceMember(nameof(ST.ST02))]
        public string TransactionSetControlNumber { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.BPR))]
        public FinancialInformation FinancialInformation { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.TRN))]
        public ReassociationTraceNumber ReassociationTraceNumber { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.CUR))]
        public ForeignCurrency ForeignCurrency { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.REF))]
        public List<HeaderRef> HeaderRefs { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.DTM))]
        public HeaderDate ProductionDate { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.Loop1000))]
        public List<TransactionEntity> Loop1000 { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.Loop2000))]
        public List<HeaderLoop> Loop2000 { get; set; }

        [Write(false)]
        [SourceMember(nameof(ST.PLB))]
        public List<ProviderAdjustment> ProviderAdjustments { get; set; }

        [SourceMember(nameof(ST.SE01))]
        public string TransactionSegmentCount { get; set; }

        [SourceMember(nameof(ST.SE02))]
        public string TransactionSetControlNumber2 { get; set; }
    }
}