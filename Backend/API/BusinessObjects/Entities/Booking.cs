using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("Booking", Schema = "public")]
    public class Booking {
        [Key]
        [StringLength(20)]
        public string BookingID { get; set; }
        public DateTime? BookingTime { get; set; }
        public double? TotalAmount { get; set; }
        public string? BookingStatus { get; set; }
        public bool? PaymentStatus { get; set; }

        // [ForeignKey("Payment")]
        public string? PaymentID { get; set; }

        [ForeignKey("Customer")]
        public string CustomerID { get; set; }

        [ForeignKey("Employee")]
        public string EmployeeID { get; set; }

        public virtual Payment Payment { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual ICollection<BookingDetail> BookingDetails { get; set; }
    }
}