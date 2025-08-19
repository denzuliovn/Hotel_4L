using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Amenities", Schema = "public")]
    public class Amenities {
        [Key, Column(Order = 0)]
        public string RTypeID { get; set; }

        [Key, Column(Order = 1)]
        public string AmenityName { get; set; }

        public virtual RoomType RoomType { get; set; }
    }
}