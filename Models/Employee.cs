using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CodeFirst.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public int? Dept_id { get; set; }
        public virtual Department? Department { get; set; }
        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
