using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogVendor
    {
        public int Id { get; set; }
        public int FId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Type { get; set; }
        public string? Location { get; set; }
        public string? Class { get; set; }
        public string? Route { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
        public Nullable<decimal> GaylordWeight { get; set; }
        public Nullable<decimal> WoodenPalletWeight { get; set; }
    }
}
