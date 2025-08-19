using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("Payment", Schema = "public")]
    public class Payment {
        [Key]
        [StringLength(20)]
        public string PaymentID { get; set; }
        public DateTime? PaymentTime { get; set; }
        public string? Method { get; set; }
        public string Details { get; set; }
        public double? TotalAmount { get; set; }

        [ForeignKey("PaymentCard")]
        public string? PAN { get; set; }

        [ForeignKey("Booking")]
        public string BookingID { get; set; }

        public virtual PaymentCard PaymentCard { get; set; }
        public virtual Booking Booking { get; set; }
    }
}