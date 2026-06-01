using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(Loop2100))]
    [Table("stg.ClaimPayment")]
    [IncludeInTypeMapping]
    public class ClaimPayment : Base
    {
        [Key]
        [Ignore]
        public long ClaimPaymentId { get; set; }

        [Ignore]
        public long HeaderLoopId { get; set; }

        [SourceMember(nameof(Loop2100.CLP01))]
        public string ClaimStatusIdentifier { get; set; }

        [SourceMember(nameof(Loop2100.CLP02))]
        public string ClaimStatusCode { get; set; }

        [SourceMember(nameof(Loop2100.CLP03))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(Loop2100.CLP04))]
        public string MonetaryAmount2 { get; set; }

        [SourceMember(nameof(Loop2100.CLP05))]
        public string MonetaryAmount3 { get; set; }

        [SourceMember(nameof(Loop2100.CLP06))]
        public string ClaimFilingIndicatorCode { get; set; }

        [SourceMember(nameof(Loop2100.CLP07))]
        public string ReferenceIdentification { get; set; }

        [SourceMember(nameof(Loop2100.CLP08))]
        public string FacilityCodeValue { get; set; }

        [SourceMember(nameof(Loop2100.CLP09))]
        public string ClaimFrequencyTypeCode { get; set; }

        [SourceMember(nameof(Loop2100.CLP11))]
        public string DiagnosisRelatedGroupCode { get; set; }

        [SourceMember(nameof(Loop2100.CLP12))]
        public string Quantity { get; set; }

        [SourceMember(nameof(Loop2100.CLP13))]
        public string PercentageAsstring { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.CAS))]
        public List<ClaimAdjustment> ClaimAdjustments { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.NM1))]
        public List<ClaimPaymentEntityName> Entities { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.MIA))]
        public InpatientAdjudicationInformation InpatientAdjudicationInformation { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.MOA))]
        public OutpatientAdjudicationInformation OutpatientAdjudicationInformation { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.REF))]
        public List<ClaimPaymentRef> ClaimPaymentRefs { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.DMT))]
        public List<ClaimPaymentDate> ClaimPaymentDates { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.PER))]
        public List<ClaimPaymentPer> ClaimContactInformation { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.AMT))]
        public List<ClaimPaymentAmount> ClaimPaymentAmount { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.QTY))]
        public List<ClaimPaymentQuantity> ClaimPaymentQuantity { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2100.Loop2110))]
        public List<ClaimServicePayment> ClaimServicePayments { get; set; }
    }
}