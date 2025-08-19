using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("EService_BDetail", Schema = "public")]
    public class EService_BDetail {
        [Key, Column(Order = 0)]
        public string DetailID { get; set; }

        [Key, Column(Order = 1)]
        public string EServiceID { get; set; }
        public int? Quantity { get; set; }

        public virtual BookingDetail BookingDetail { get; set; }
        public virtual ExtraService ExtraService { get; set; }
    }
}