using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(Loop2000))]
    [Table("stg.HeaderLoop")]
    [IncludeInTypeMapping]
    public class HeaderLoop : Base
    {
        [Key]
        [Ignore]
        public long HeaderLoopId { get; set; }

        [Ignore]
        public long GroupHeaderId { get; set; }

        [SourceMember(nameof(Loop2000.LX01))]
        public string HeaderNumber { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2000.TS3))]
        public ProviderSummaryInformation ProviderSummaryInformation { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2000.TS2))]
        public ProviderSupplementalSummaryInformation ProviderSupplementalSummaryInformation { get; set; }

        [Write(false)]
        [SourceMember(nameof(Loop2000.Loop2100))]
        public List<ClaimPayment> ClaimPayments { get; set; }
    }
}