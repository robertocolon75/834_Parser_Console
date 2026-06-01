using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F834;
using AutoMapper;
using AutoMapper.Configuration.Annotations;

namespace _834FileParserConsole.Models
{
    [AutoMap(typeof(N4))]
    public class N4S : Base
    {
        [SourceMember(nameof(N4.N401))]
        public string CityName { get; set; }

        [SourceMember(nameof(N4.N402))]
        public string StateCode { get; set; }

        [SourceMember(nameof(N4.N403))]
        public string ZipCode { get; set; }

        [Ignore]
        public string MemberKey { get; set; }
    }

    [AutoMap(typeof(N4))]
    [Table("stg.N4")]
    [IncludeInTypeMapping]
    public class MemPrvN4 : N4S
    {
        [Key]
        public long NS4Id { get; set; }

        public string Npi { get; set; }

        [SourceMember(nameof(N4.N405))]
        public string LocationQualifier { get; set; }

        [SourceMember(nameof(N4.N406))]
        public string LocationIdentifier { get; set; }

        [Ignore]
        public string IdentifierCode { get; set; }

        //public long MemberProviderNameId { get; set; }
    }

    [AutoMap(typeof(N4))]
    [Table("stg.CoordinationOfBenefitsN4")]
    [IncludeInTypeMapping]
    public class COBN4 : N4S
    {
        [Key]
        public long CoordinationOfBenefitsN4Id { get; set; }

        public long CoordinationOfBenefitsRefId { get; set; }
    }
}