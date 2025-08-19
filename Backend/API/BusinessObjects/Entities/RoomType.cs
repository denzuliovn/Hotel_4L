using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("RoomType", Schema = "public")]
    public class RoomType {
        [Key]
        [StringLength(3)]
        public string RTypeID { get; set; }
        public string TypeName { get; set; } // Use the enum here
        public double? Price { get; set; }
        public int? MaxGuests { get; set; }
        public double? Area { get; set; }

        public virtual ICollection<Services> Services { get; set; }
        public virtual ICollection<Amenities> Amenities { get; set; }
        public virtual ICollection<Figures> Figures { get; set; }
    }
}