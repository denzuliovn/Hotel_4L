using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("PriceHistory", Schema = "public")]
    public class PriceHistory {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [ForeignKey("Room")]
        public string RoomID { get; set; }
        public DateTime? Date { get; set; }
        public double? Price { get; set; }

        public virtual Room Room { get; set; }
    }
}