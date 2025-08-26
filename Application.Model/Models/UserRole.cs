using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Model.Models
{
    public partial class UserRole
    {
        public int? RoleId { get; set; }
        public string? UserId { get; set; }        
    }
}
