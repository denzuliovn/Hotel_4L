using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Employee", Schema = "public")]
    public class Employee {
        [Key]
        [StringLength(9)]
        public string EmployeeID { get; set; }
        public string EName { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? HireDate { get; set; }
        public double? Salary { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        [ForeignKey("Manager")]
        public string ManagerID { get; set; }

        public virtual Manager Manager { get; set; }
        public virtual ICollection<Shift> Shifts { get; set; }
    }
}