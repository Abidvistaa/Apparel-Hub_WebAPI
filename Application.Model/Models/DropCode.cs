
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class DropCode
    {
        public int Id { get; set; }
        public string? Dropcode { get; set; }
        public string? Description { get; set; }
        [NotMapped]
        public string? ActionBy { get; set; }
		public DateTime? ActionDate { get; set; }
	}
}
