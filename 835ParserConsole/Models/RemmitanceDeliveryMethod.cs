using AptusEdiParser.Attributes;
using AptusEdiParser.Models.F835;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Dapper.Contrib.Extensions;

namespace _835ParserConsole.Models
{
    [AutoMap(typeof(RDM))]
    [Table("stg.RemmitanceDeliveryMethod")]
    [IncludeInTypeMapping]
    public class RemmitanceDeliveryMethod : Base
    {
        [Key]
        [Ignore]
        public long RemmitanceDeliveryMethodId { get; set; }

        [Ignore]
        public long TransactionEntityId { get; set; }

        [SourceMember(nameof(RDM.RDM01))]
        public string ReportTransmissionCode { get; set; }

        [SourceMember(nameof(RDM.RDM02))]
        public string PayeeName { get; set; }

        [SourceMember(nameof(RDM.RDM03))]
        public string CommunicationNumber { get; set; }
    }
}