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
    [AutoMap(typeof(BPR))]
    [Table("stg.FinancialInformation")]
    [IncludeInTypeMapping]
    public class FinancialInformation : Base
    {
        [Key]
        [Ignore]
        public long FinancialInformationId { get; set; }

        [Ignore]
        public long InterchangeControlHeaderId { get; set; }

        [SourceMember(nameof(BPR.BPR01))]
        public string TransactionHandlingCode { get; set; }

        [SourceMember(nameof(BPR.BPR02))]
        public string MonetaryAmount { get; set; }

        [SourceMember(nameof(BPR.BPR03))]
        public string CreditDebitFlagCode { get; set; }

        [SourceMember(nameof(BPR.BPR04))]
        public string PaymentMethodCode { get; set; }

        [SourceMember(nameof(BPR.BPR05))]
        public string PaymentFormatCode { get; set; }

        [SourceMember(nameof(BPR.BPR06))]
        public string DFIIdNumberQualifier { get; set; }

        [SourceMember(nameof(BPR.BPR07))]
        public string DFIIdentificationNumber { get; set; }

        [SourceMember(nameof(BPR.BPR08))]
        public string AccountNumberQualifier { get; set; }

        [SourceMember(nameof(BPR.BPR09))]
        public string AccountNumber { get; set; }

        [SourceMember(nameof(BPR.BPR10))]
        public string OriginatingCompanyIdentifier { get; set; }

        [SourceMember(nameof(BPR.BPR11))]
        public string OriginatingCompanySupplementalCode { get; set; }

        [SourceMember(nameof(BPR.BPR12))]
        public string DFIIdNumberQualifier2 { get; set; }

        [SourceMember(nameof(BPR.BPR13))]
        public string DFIIdentificationNumber2 { get; set; }

        [SourceMember(nameof(BPR.BPR14))]
        public string AccountNumberQualifier2 { get; set; }

        [SourceMember(nameof(BPR.BPR15))]
        public string AccountNumber2 { get; set; }

        [SourceMember(nameof(BPR.BPR16))]
        public string InformationDate { get; set; }
    }
}