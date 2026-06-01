using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(Loop2110))]
    [Table("stg.ClaimServicePayment")]
    [IncludeInTypeMapping]
    public class ClaimServicePayment : Base
    {
        [Key]
        [Ignore]
        public long ClaimServicePaymentId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }

        [SourceMember(nameof(Loop2110.SVC01_01))]
        public string ServiceIdQualifier { get; set; }

        [SourceMember(nameof(Loop2110.SVC01_02))]
        public string ServiceId { get; set; }

        [SourceMember(nameof(Loop2110.SVC02))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(Loop2110.SVC03))]
        public string MonetaryAmount2 { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.SVC04))]
        public string ServiceId2 { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.SVC05))]
        public string Quantity { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.SVC06))]
        public string CompositeMedicalProcedureIdentifier { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.SVC07))]
        public string Quantity2 { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.DTM))]
        public List<ClaimServicePaymentDate> ClaimServicePaymentDates { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.CAS))]
        public List<ClaimServicePaymentAdjustment> ClaimServiceAdjustments { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.REF))]
        public List<ClaimServicePaymentRef> ClaimServicePaymentRefs { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.AMT))]
        public List<ClaimServicePaymentAmount> ServiceSupplementalAmount { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.QTY))]
        public List<ClaimServicePaymentQuantity> ServiceSupplementalQuantity { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2110.LQ))]
        public List<HealthCareRemarkCode> HealthCareRemarkCodes { get; set; }
    }
}