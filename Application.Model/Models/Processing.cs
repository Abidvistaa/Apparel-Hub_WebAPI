using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class Processing
    {
		public int Id { get; set; }
		public string? ProcessNo { get; set; }
        public string? IncomingBarcode { get; set; }
		public string? ProductName { get; set; }
		public decimal? Weight { get; set; }
		public int? BycycleUnit { get; set; }
		public string? EID { get; set; }
		public string? SID { get; set; }
		public string? DropCode { get; set; }
		public string? ActionBy { get; set; }
		public DateTime ActionDate { get; set; }
	}
}
