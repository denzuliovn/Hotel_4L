using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Guest_BDetail", Schema = "public")]
    public class Guest_BDetail {
        [Key, Column(Order = 0)]
        public string DetailID { get; set; }

        [Key, ForeignKey("Guest"), Column("GuestID")]
        public string GuestID { get; set; }

        // [Key, Column(Order = 2)]
        // public string GName { get; set; }

        public virtual BookingDetail BookingDetail { get; set; }
        public virtual Guest Guest { get; set; }
    }
}