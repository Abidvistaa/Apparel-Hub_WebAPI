using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogDropCode
    {
        public int Id { get; set; }
        public int? FId { get; set; }
        public string? Dropcode { get; set; }
        public string? Description { get; set; }
        public string? ActionStatus { get; set; }
        public string? ActionBy { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
