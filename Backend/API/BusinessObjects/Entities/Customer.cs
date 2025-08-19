using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("Customer", Schema = "public")]
    public class Customer {
        [Key]
        [StringLength(9)]
        public string CustomerID { get; set; }

        public string CName { get; set; }
        public string? Gender { get; set; }
        public string Email { get; set; }
        public DateTime? DOB { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string IDCard { get; set; }
        public int? Point { get; set; }

        // [ForeignKey("PaymentCard")]
        public string? PAN { get; set; }

        public virtual PaymentCard PaymentCard { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
    }
}