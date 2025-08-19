using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Figures", Schema = "public")]
    public class Figures {
        [Key, Column(Order = 0)]
        public string RTypeID { get; set; }

        [Key, Column(Order = 1)]
        public string FigureURL { get; set; }

        public virtual RoomType RoomType { get; set; }
    }
}