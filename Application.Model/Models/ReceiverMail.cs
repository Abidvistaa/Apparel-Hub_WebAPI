using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class ReceiverMail
    {
        public int Id { get; set; }
        public string? EmailAddress { get; set; }
        public DateTime ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public string? Status { get; set; }
    }
}
