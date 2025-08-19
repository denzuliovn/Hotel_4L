using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("BookingDetail", Schema = "public")]
    public class BookingDetail {
        [Key]
        [StringLength(20)]
        public string DetailID { get; set; }
        public DateTime? CheckinDate { get; set; }
        public DateTime? CheckoutDate { get; set; }
        public string DetailStatus { get; set; }
        public double? PricePerDay { get; set; }
        public double? TotalPrice { get; set; }

        [ForeignKey("Booking")]
        public string BookingID { get; set; }

        [ForeignKey("Room")]
        public string RoomID { get; set; }

        public virtual Booking Booking { get; set; }
        public virtual Room Room { get; set; }
        public virtual ICollection<Guest_BDetail> Guest_BDetails { get; set; }
        public virtual ICollection<EService_BDetail> EService_BDetails { get; set; }
    }
}