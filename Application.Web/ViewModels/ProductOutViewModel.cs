
using Application.Model.Models;
using System;
using System.Collections.Generic;
namespace Application.Web.ViewModels
{
    public partial class ProductOutViewModel
    {
        public int Id { get; set; }
        public string? OutNo { get; set; }
        public string? OutNoPlusCountry { get; set; }
        public int? ContainerId { get; set; }
        public string? ProductId { get; set; }        
        public string? ProductCode { get; set; }
        public string? NumericCode { get; set; }
        public string? ProductWeight { get; set; }
        public int? BycylceUnit { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public bool? IsEstimate { get; set; }
        public string? ActionDateForTab { get; set; }
    }
}
