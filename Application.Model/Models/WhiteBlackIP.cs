using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class WhiteBlackIP
    {
        public int Id { get; set; }
        public string? IPAddress { get; set; }
        public string? Status { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
