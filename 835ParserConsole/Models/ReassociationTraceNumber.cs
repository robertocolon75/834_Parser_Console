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
    [AutoMap(typeof(TRN))]
    [Table("stg.ReassociationTraceNumber")]
    [IncludeInTypeMapping]
    public class ReassociationTraceNumber : Base

    {
        [Key]
        [Ignore]
        public long ReassociationTraceNumberId { get; set; }

        [Ignore]
        public long InterchangeControlHeaderId { get; set; }

        [SourceMember(nameof(TRN.TRN01))]
        public string TraceTypeCode { get; set; }

        [SourceMember(nameof(TRN.TRN02))]
        public string ReferenceIdentification { get; set; }

        [SourceMember(nameof(TRN.TRN03))]
        public string OriginatingCompanyIdentifier { get; set; }

        [SourceMember(nameof(TRN.TRN04))]
        public string ReferenceIdentification2 { get; set; }
    }
}