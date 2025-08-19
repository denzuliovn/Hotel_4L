using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Guest", Schema = "public")]
    public class Guest {
        [Key]
        public string GuestID { get; set; }

        // [Key, Column(Order = 1)]
        public string GName { get; set; }
        public DateTime? DOB { get; set; }
        public string? Guardian { get; set; }

        public virtual ICollection<Guest_BDetail> Guest_BDetails { get; set; }
    }
}