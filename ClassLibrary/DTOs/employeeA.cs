using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.DTOs
{
    public class employeeA
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly Birthdate { get; set; }
        public string Ssn { get; set; } = null!;
        public DateOnly Hiredate { get; set; }
        public DateOnly? Terminationdate { get; set; }
        public List<employeeRole> Roles { get; set; } = new List<employeeRole>();
    }
}
