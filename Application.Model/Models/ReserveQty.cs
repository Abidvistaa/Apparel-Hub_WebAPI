using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Model.Models
{
    public partial class ReserveQty
    {
        public int? Id { get; set; }
        public int? ProductCodeId { get; set; }
        public string? AlphanumericCode { get; set; }
        public int? CustomerId { get; set; }
        public int? ReservedQty { get; set; }
        public string? ActionDate { get; set; }
        public bool? Status { get; set; }
        public string? InvoiceNo { get; set; }

    }
}
