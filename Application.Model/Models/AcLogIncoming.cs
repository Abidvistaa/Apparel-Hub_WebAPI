using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class AcLogIncoming
    {
        public int Id { get; set;}
        public int FId { get; set; }
        public string? IncomingNo { get; set; }
        public DateTime? UnloadingDate { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set;}
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Type { get; set; }
        public string? Location { get; set; }
        public string? Class { get; set; }
        public string? Route { get; set; }
        public string? RouteNo { get; set; }
        public Nullable<int> VendorId { get; set; }
        public string? TruckNo { get; set; }
        public System.Boolean ResetInNo { get; set; }
        public System.Boolean ModifyInNo { get; set; }
        public string? NextInNo { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime ActionDate { get; set; }
        public string? VehicleType { get; set; }
        public string? SealNo { get; set; }
        public string? Status { get; set; }
        public string? Unloader { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? FinishedTime { get; set; }
    }
}

