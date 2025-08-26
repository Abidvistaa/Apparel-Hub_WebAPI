using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogExportingAgent
    {
        public int Id { get; set; }
        public int? FId { get; set; }
        public string? Name { get; set; }
        public string? CountryOfOrigin { get; set; }
        public string? PortOfLoading { get; set; }
        public string? PlaceOfDelivery { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
        public DateTime? ActionDate { get; set; }
    }
}
