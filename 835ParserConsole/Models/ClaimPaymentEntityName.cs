using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(NM1))]
    [Table("stg.ClaimPaymentEntityName")]
    [IncludeInTypeMapping]
    public class ClaimPaymentEntityName : Base
    {
        [Key]
        [Ignore]
        public long ClaimPaymentEntityNameId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }

        [SourceMember(nameof(NM1.NM101))]
        public string EntityIdentifierCode { get; set; }

        [SourceMember(nameof(NM1.NM102))]
        public string EntityTypeQualifier { get; set; }

        [SourceMember(nameof(NM1.NM103))]
        public string LastName { get; set; }

        [SourceMember(nameof(NM1.NM104))]
        public string FirstName { get; set; }

        [SourceMember(nameof(NM1.NM105))]
        public string MiddleName { get; set; }

        [SourceMember(nameof(NM1.NM107))]
        public string Suffix { get; set; }

        [SourceMember(nameof(NM1.NM108))]
        public string IdentificationCodeQualifier { get; set; }

        [SourceMember(nameof(NM1.NM109))]
        public string IdentificationCode { get; set; }
    }
}