using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogIncomingProduct
    {
        public int Id { get; set; }
        public int FId { get; set; }
        public string? IncomingNo { get; set; }
        public string? AlphaNumericCode { get; set; }
        public string? NumericCode { get; set; }
        public string? Packing { get; set; }
        public decimal? Weight { get; set; }
        public int? BycycleUnit { get; set; }
        public decimal? Boxweight { get; set; }
        public DateTime ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public string? Nickname { get; set; }
        public decimal? GaylordWeight { get; set; }
        public decimal? WoodenWeight { get; set; }
        public string? Barcode { get; set; }
        public string? Status { get; set; }
        public string? ActionStatus { get; set; }
    }
}
