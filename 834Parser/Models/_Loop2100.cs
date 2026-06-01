using AptusEdiParser.Models.F834;
using AutoMapper;

namespace _834FileParserConsole.Models
{
    [AutoMap(typeof(Loop2100))]
    public class _Loop2100 : MemberProviderName
    {
        //[Ignore]
        public MemberProviderName MemberProviderName
        {
            get
            {
                return new MemberProviderName
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    MiddleName = MiddleName,
                    Identifier = Identifier,
                    IdentifierCode = IdentifierCode,
                    IdentificationCodeQualifier = IdentificationCodeQualifier,
                    TypeQualifier = TypeQualifier,
                    MemberKey = MemberKey,

                    Npi = Npi,
                    //File834Id = File834Id,
                };
            }
        }

        public MemPrvPer PER { get; set; }

        public MemPrvN3 N3 { get; set; }

        public MemPrvN4 N4 { get; set; }

        public MemberDemographics DMG { get; set; }

        public List<MemberPolicyAmount> AMT { get; set; }

        public List<MemberLanguage> LUI { get; set; }
    }
}