using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Shift", Schema = "public")]
    public class Shift {
        [Key, Column(Order = 0)]
        public DateTime ShiftDate { get; set; }

        [Key, Column(Order = 1)]
        public int ShiftOrder { get; set; }

        [Key, Column(Order = 2)]
        public string EmployeeID { get; set; }

        public virtual Employee Employee { get; set; }
    }
}