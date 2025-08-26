using System;

namespace Application.Web.ViewModels
{
    public partial class ContainerViewModel
    {
        public int Id { get; set; }
        public string? OutNo { get; set; }
        public string? OutNoPlusCountry { get; set; }
        public string? ContainerNo { get; set; }     
        public string? BookingNo { get; set; }
        public string? ReferenceNo { get; set; }
        public DateTime? LoadingDate { get; set; }
        public DateTime? BillingDate { get; set; }
        public int? CustomerId { get; set; }
        public int? FinalDestinationCustomerId { get; set; }
        public int? ForwardingAgentId { get; set; }
        public int? ExportingAgentId { get; set; }
        public string? SealNo { get; set; }
        public Nullable<decimal> TareWeight { get; set; }
        public string? Size { get; set; }
        public string? InvoiceNo { get; set; }
        public string? NIT { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ClosingDate { get; set; }
        public string? ManagedBy { get; set; }
        public string? CustomerName { get; set; }
        public string? ForwardingAgent { get; set; }
        public string? ExportingAgent { get; set; }
        public string? CountryName { get; set; }
        public double? BanckServiceFee { get; set; }
        public Nullable<double> Labor { get; set; }
        public Nullable<double> Freight { get; set; }
        public Nullable<double> StorageFee { get; set; }
        public Nullable<double> PreviousBalance { get; set; }
        public string OperatorName { get; set; }
        public string TrailerTag { get; set; }
        public string LoadingDateString { get; set; }
        public string BillingDateString { get; set; }
        public string InvoiceStatus { get; set; }
        public string? CCode { get; set; }
        public string? Address { get; set; }
        public string? OtherdA { get; set; }
        public string? OtherdB { get; set; }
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
        public string? VendorName { get; set; }
    }
}
