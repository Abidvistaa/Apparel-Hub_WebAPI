using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Model.Models
{
    public partial class User
    {
        [Key]
        public string? Id { get; set; }
        public string? Username { get; set; }        
        public string? Password { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public bool? IsActive { get; set; }
        public string? Name { get; set; }
        public bool? IsManual { get; set; }
        public string? ActionBy { get; set; }
        public bool? IsDelete { get; set; }
        public string? Email { get; set; }
        public string? LoginIP { get; set; }
        [NotMapped]
        public int? RoleId { get; set; }
    }
}
