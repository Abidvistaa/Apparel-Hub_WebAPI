using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Application.Web.ViewModels
{
    public class IncomingViewModel
    {
        public int Id { get; set; }
        public string? IncomingNo { get; set; }
        public DateTime? UnloadingDate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Type { get; set; }
        public string? Location { get; set; }
        public string? Class { get; set; }
        public string? Route { get; set; }
        public string? RouteNo { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string? TruckNo { get; set; }
        public string? ActionDateForTab { get; set; }
        public string? IncomingNoPlusVendorCode { get; set; }
        public string? VehicleType { get; set; }
        public string? SealNo { get; set; }
        public string? Status { get; set; }
        public string? Unloader { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? FinishedTime { get; set; }
    }
}