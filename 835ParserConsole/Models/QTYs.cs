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
    [AutoMap(typeof(QTY))]
    public class QTYs : Base
    {
        [SourceMember(nameof(QTY.QTY01))]
        public string QuantityQualifier { get; set; }

        [SourceMember(nameof(QTY.QTY02))]
        public string Quantity { get; set; }
    }

    [Table("stg.ClaimPaymentQty")]
    [IncludeInTypeMapping]
    public class ClaimPaymentQuantity : QTYs
    {
        [Key]
        [Ignore]
        public long ClaimPaymentQtyId { get; set; }

        [Ignore]
        public long ClaimPaymentId { get; set; }
    }

    [Table("stg.ClaimServicePaymentQty")]
    [IncludeInTypeMapping]
    public class ClaimServicePaymentQuantity : QTYs
    {
        [Key]
        [Ignore]
        public long ClaimServicePaymentQtyId { get; set; }

        [Ignore]
        public long ClaimServicePaymentId { get; set; }
    }
}