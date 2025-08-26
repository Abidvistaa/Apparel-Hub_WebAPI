using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogCustomer
    {
        public int Id { get; set; }
        public int? FId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public Nullable<int> Ccode { get; set; }
        public string? NIT { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? FinalDestination { get; set; }
        public double? BankServiceFee { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? InvoiceStatus { get; set; }
    }
}
