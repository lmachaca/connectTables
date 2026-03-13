using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.DTOs
{
    public class permissioncs
    {
        public int Id { get; set; }
        public string PermissionName { get; set; } = null!;
        public string? PermissionDescription { get; set; }
    }
}
