using System;
using System.Collections.Generic;

namespace Application.Model.Models
{
    public partial class AcLogSorterTable
    {
        public int Id { get; set; }
        public int FId { get; set; }
        public string? SorterId { get; set; }
        public string? Name { get; set; }
        public string? ActionStatus { get; set; }
        public string? ActionBy { get; set; }
        public DateTime ActionDate { get; set; }
    }
}

