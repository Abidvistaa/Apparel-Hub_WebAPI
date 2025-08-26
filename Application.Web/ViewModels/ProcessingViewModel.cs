
using Application.Model.Models;
using System;
using System.Collections.Generic;
namespace Application.Web.ViewModels
{
    public partial class ProcessingViewModel
    {
		public int Id { get; set; }
		public string? ProcessNo { get; set; }
		public string? IncomingBarcode { get; set; }
		public string? IncomingNo { get; set; }
		public string? ProductName { get; set; }
		public decimal? Weight { get; set; }
		public int? BycycleUnit { get; set; }
		public string? EID { get; set; }
		public string? StaffName { get; set; }
		public string? SID { get; set; }
        public string? EmpPlusSorterTable { get; set; }
        public string? DropCode { get; set; }
		public string? DropCodeDes { get; set; }
		public string? ActionBy { get; set; }
		public DateTime? ActionDate { get; set; }
		public string? ActionDateForTab { get; set; }
		public decimal? IncomingWeight { get; set; }
		public decimal? SortedWeight { get; set; }
		public decimal? RemainWeight { get; set; }
		public int? IncomingBiUnit { get; set; }
		public int? SortedBiUnit { get; set; }
		public int? RemainBiUnit { get; set; }
		public int? Unit { get; set; }
	}
}
