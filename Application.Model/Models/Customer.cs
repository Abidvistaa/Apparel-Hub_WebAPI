
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class Customer
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public int? Ccode { get; set; }
        public string? NIT { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? FinalDestination { get; set; }
        public double? BanckServiceFee { get; set; }
        public string? InvoiceStatus { get; set; }
        [NotMapped]
        public string? ActionBy { get; set; }


    }
}
