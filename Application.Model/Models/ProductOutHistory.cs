using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class ProductOutHistory
    {
        [Key]
        public int HistoryId { get; set; }
        public string? Id { get; set; }
        public string? BarcodeId { get; set; }
        public string? NumericCode { get; set; }
        [Column("Code")]
        public string? AlphanumericCode { get; set; }
        public decimal? Weight { get; set; }
        public int? BycycleUnit { get; set; }
        public int? Status { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? ActionBy { get; set; }
    }
}
