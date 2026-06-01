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
    [AutoMap(typeof(N4))]
    public class N4s : Base
    {
        [SourceMember(nameof(N4.N401))]
        public string CityName { get; set; }

        [SourceMember(nameof(N4.N402))]
        public string StateOrProvinceCode { get; set; }

        [SourceMember(nameof(N4.N403))]
        public string PostalCode { get; set; }

        [SourceMember(nameof(N4.N404))]
        public string CountryCode { get; set; }

        [SourceMember(nameof(N4.N407))]
        public string CountrySubdivisionCode { get; set; }
    }

    [Table("stg.TransactionEntityN4")]
    [IncludeInTypeMapping]
    public class TransactionEntityN4 : N4s
    {
        [Key]
        [Ignore]
        public long TransactionEntityN4Id { get; set; }

        [Ignore]
        public long TransactionEntityId { get; set; }
    }
}