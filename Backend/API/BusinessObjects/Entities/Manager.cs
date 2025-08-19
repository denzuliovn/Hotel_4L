using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Manager", Schema = "public")]
    public class Manager {
        [Key]
        [StringLength(9)]
        public string ManagerID { get; set; }
        public string MName { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? HireDate { get; set; }
        public double? Salary { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}