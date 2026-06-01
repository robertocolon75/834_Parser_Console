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
    [AutoMap(typeof(LQ))]
    [Table("stg.HealthCareRemarkCodes")]
    [IncludeInTypeMapping]
    public class HealthCareRemarkCode : Base
    {
        [Key]
        [Ignore]
        public long HealthCareRemarkCodesId { get; set; }

        [Ignore]
        public long ClaimServicePaymentId { get; set; }

        [SourceMember(nameof(LQ.LQ01))]
        public string CodeListQualifierCode { get; set; }

        [SourceMember(nameof(LQ.LQ02))]
        public string IndustryCode { get; set; }
    }
}