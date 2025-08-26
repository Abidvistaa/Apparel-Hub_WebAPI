using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class ProductOut
    {
        public int Id { get; set; }
        public string? OutNo { get; set; }
        public int? ContainerId { get; set; }
        public string? ProductId { get; set; }
        public string? AlphanumericCode { get; set; }
        public string? NumericCode { get; set; }
        public decimal? Weight { get; set; }
        public int? BycycleUnit { get; set; }
        public int? Status { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public bool? IsEstimate { get; set; }
    }
}
