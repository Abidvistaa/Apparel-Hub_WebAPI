
using Application.Model.Models;
using System;
using System.Collections.Generic;
namespace Application.Web.ViewModels
{
    public partial class IncomingProductViewModel
    {
        public int Id { get; set; }
        public string? IncomingNo { get; set; }
        public string? AlphaNumericCode { get; set; }
        public string? NumericCode { get; set; }
        public string? Packing { get; set; }
        public decimal? Weight { get; set; }
        public int? BycycleUnit { get; set; }
        public DateTime ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionDateForTab { get; set; }
        public string? VendorCode { get; set; }
        public Nullable<decimal> Boxweight { get; set; }
        public string Department { get; set; }
        public Nullable<decimal> GaylordWeight { get; set; }
        public Nullable<decimal> WoodenWeight { get; set; }
        public string? IncomingNoPlusVendorCode { get; set; }
        public string? Nickname { get; set; }
        public string? Barcode { get; set; }
    }
}
