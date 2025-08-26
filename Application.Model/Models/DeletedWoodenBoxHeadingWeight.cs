using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class DeletedWoodenBoxHeadingWeight
    {
        public int Id { get; set; }
        public int? FId { get; set; }
        public string? Heading { get; set; }
        public decimal? Weight { get; set; }
        public string? ActionBy { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
