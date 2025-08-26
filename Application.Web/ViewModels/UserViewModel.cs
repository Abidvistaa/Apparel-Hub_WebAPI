
using Application.Model.Models;
using System;
using System.Collections.Generic;
namespace Application.Web.ViewModels
{
    public partial class UserViewModel
    {
        public string? Id { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public DateTime? Created { get; set; }        
        public bool? IsActive { get; set; }
        public string? ActionBy { get; set; }
        public string? LoginIP { get; set; }
        public DateTime? LastLoginTime { get; set; }
    }
}
