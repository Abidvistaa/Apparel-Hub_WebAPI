using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogForwardingAgent
    {
        public int Id { get; set; }
        public int FId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
