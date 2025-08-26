
using Application.Model.Models;
using System;
using System.Collections.Generic;
namespace Application.Web.ViewModels
{
    public partial class ProductViewModel
    {
        public string? Id { get; set; }
        public string? ProductWeightBarcodePath { get; set; }
        public string? NumericCode { get; set; }
        public string? AlphanumericCode { get; set; }
        public decimal? Weight { get; set; }
        public int? BycycleUnit { get; set; }
        public decimal? C1Price { get; set; }
        public int? Status { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public string? Department { get; set; }
        public string? ActionDateForTab { get; set; }
    }
}
