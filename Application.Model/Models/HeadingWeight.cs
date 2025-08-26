using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class HeadingWeight
    {
        public int Id { get; set; }
        public string? Heading { get; set; }
        public decimal? Weight { get; set; }
        public string? ActionBy { get; set; }
        public DateTime ActionDate { get; set; }
    }
}
