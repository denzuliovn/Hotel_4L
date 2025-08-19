using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Services", Schema = "public")]
    public class Services {
        [Key, Column(Order = 0)]
        public string RTypeID { get; set; }

        [Key, Column(Order = 1)]
        public string ServiceName { get; set; }

        public virtual RoomType RoomType { get; set; }
    }
}