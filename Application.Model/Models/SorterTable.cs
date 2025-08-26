using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class SorterTable
    {
        public int Id { get; set; }
        public string? SorterId { get; set; }
        public string? Name { get; set; }
        [NotMapped]
        public string? ActionBy { get; set; }
        public DateTime ActionDate { get; set; }
	}
}
