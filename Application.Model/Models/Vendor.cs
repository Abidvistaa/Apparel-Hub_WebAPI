using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class Vendor
    {
        public int Id { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Type { get; set; }
        public string? Location { get; set; }
        public string? Class { get; set; }
        public string? Route { get; set; }
        [NotMapped]
        public string? ActionBy { get; set; }
        public Nullable<decimal> GaylordWeight { get; set; }
        public Nullable<decimal> WoodenPalletWeight { get; set; }
    }
}
