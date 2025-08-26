using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class ExportingAgent
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CountryOfOrigin { get; set; }
        public string? PortOfLoading { get; set; }
        public string? PlaceOfDelivery { get; set; }
        [NotMapped]
        public string? ActionBy { get; set; }
    }
}
