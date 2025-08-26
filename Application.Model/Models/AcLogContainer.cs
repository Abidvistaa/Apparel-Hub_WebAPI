
namespace Application.Model.Models
{
    public partial class AcLogContainer
    {
        public int Id { get; set;}
        public int FId { get; set; }
        public string? OutNo { get; set; }
        public bool? ResetOutNo { get; set; }
        public bool? ModifyOutNo { get; set;}
        public string? NextOutNo { get; set; }
        public string? ContainerNo { get; set;}
        public string? BookingNo { get; set; }
        public string? ReferenceNo { get; set; }
        public Nullable<System.DateTime> LoadingDate { get; set; }
        public Nullable<System.DateTime> BillingDate { get; set; }    
        public Nullable<int> CustomerId { get; set; }
        public Nullable<int> FinalDestinationCustomerId { get; set; }
        public Nullable<int> ForwardingAgentId { get; set; }
        public Nullable<int> ExportingAgentId { get; set; }
        public string? SealNo { get; set; }
        public Nullable<decimal> TareWeight { get; set; }
        public string? Size { get; set; }
        public string? InvoiceNo { get; set; }
        public string? NIT { get; set; }
        public string? Status { get; set; }
        public Nullable<System.DateTime> StartDate { get; set; }
        public Nullable<System.DateTime> ClosingDate { get; set; }
        public string? ManagedBy { get; set; }
        public double? BanckServiceFee { get; set; }
        public Nullable<double> Labor { get; set; }
        public Nullable<double> Freight { get; set; }
        public Nullable<double> StorageFee { get; set; }
        public Nullable<double> PreviousBalance { get; set; }
        public string? TrailerTag { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
        public string? OtherdA { get; set; }
        public string?  OtherdB { get; set; }
        public string? OtherdC { get; set; }
        public string? OtherdD { get; set; }
        public string? OtherdE { get; set; }
        public Nullable<double> OthervA { get; set; }
        public Nullable<double> OthervB { get; set; }
        public Nullable<double> OthervC { get; set; }
        public Nullable<double> OthervD { get; set; }
        public Nullable<double> OthervE { get; set; }
        public string? PaymentMethod { get; set; }
        public string? IncNo { get; set; }

    }
}
