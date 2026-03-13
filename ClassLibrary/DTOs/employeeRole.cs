using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.DTOs
{
    public class employeeRole
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? RoleDescription { get; set; }
        public DateOnly GrantedDate { get; set; }
        public DateOnly? RevokedDate { get; set; }
        public List<permissioncs> Permissions { get; set; } = new List<permissioncs>();
    }
}
