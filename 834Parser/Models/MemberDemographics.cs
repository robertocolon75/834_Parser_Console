using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F834;
using AutoMapper;
using AutoMapper.Configuration.Annotations;

namespace _834FileParserConsole.Models
{
    [AutoMap(typeof(DMG))]
    [Table("stg.MemberDemographic")]
    [IncludeInTypeMapping]
    public class MemberDemographics : Base
    {
        [Key]
        public long MemberDemographicId { get; set; }

        // public long MemberProviderNameId { get; set; }
        public string MemberKey { get; set; }

        [SourceMember(nameof(DMG.DMG01))]
        public string PeriodFormatQualifier { get; set; }

        [SourceMember(nameof(DMG.DMG02))]
        public string DOB { get; set; }

        [SourceMember(nameof(DMG.DMG03))]
        public string GenderCode { get; set; }

        [SourceMember(nameof(DMG.DMG04))]
        public string MaritalStatusCode { get; set; }

        [SourceMember(nameof(DMG.DMG05))]
        public string RaceOrEthnicity { get; set; }

        //[SourceMember(nameof(DMG.DMG051))]
        //public string RaceCode { get; set; } = "";

        [SourceMember(nameof(DMG.DMG052))]
        public string EthnicityInformation { get; set; }

        public string OtherRaceCodes { get; set; } = string.Empty;

        public void NormalizeRepetitions()
        {
            if (EthnicityInformation == null) EthnicityInformation = "";
            if (OtherRaceCodes == null) OtherRaceCodes = "";
            if (!string.IsNullOrEmpty(EthnicityInformation) && EthnicityInformation.Contains('^'))
            {
                var parts = EthnicityInformation.Split('^', StringSplitOptions.RemoveEmptyEntries);

                // El primer valor (02) es el principal
                EthnicityInformation = parts.FirstOrDefault();

                // Los demás (^I, ^C, ^7) se anexan a CampoA
                OtherRaceCodes = string.Join('|', parts.Skip(1));
            }
            if (EthnicityInformation == null) EthnicityInformation = "";
            if (OtherRaceCodes == null) OtherRaceCodes = "";
        }
    }
}