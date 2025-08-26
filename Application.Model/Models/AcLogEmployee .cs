
namespace Application.Model.Models
{
    public partial class AcLogEmployee
    {
        public int Id { get; set; }
        public int FId { get; set; }
        public string? EmpId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? EmpPhoto { get; set; }
        public string? SId { get; set; }
        public DateTime ActionDate { get; set; }
        public string? ActionBy { get; set; }
        public string? ActionStatus { get; set; }
    }
}
