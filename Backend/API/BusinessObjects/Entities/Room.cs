using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("Room", Schema = "public")]
    public class Room {
        [Key]
        [StringLength(5)]
        public string RoomID { get; set; }
        public string RoomStatus { get; set; } // Use the enum here

        [ForeignKey("RoomType")]
        public string RTypeID { get; set; }

        public virtual RoomType RoomType { get; set; }
        public virtual ICollection<BookingDetail> BookingDetails { get; set; }
    }
}