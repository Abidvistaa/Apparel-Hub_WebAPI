using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class WoodenBoxHeadingWeight
    {
        public int Id { get; set; }
        public string? Heading { get; set; }
        public int? Weight { get; set; }
        public string? ActionBy { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
