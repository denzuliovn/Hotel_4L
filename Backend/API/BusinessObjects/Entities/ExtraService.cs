using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BusinessObjects.Enums;

namespace BusinessObjects.Entities {
    // [Table("ExtraService", Schema = "public")]
    public class ExtraService {
        [Key]
        [StringLength(5)]
        public string EServiceID { get; set; }
        public string ESName { get; set; }
        public string? ESType { get; set; }
        public string Unit { get; set; }
        public double? PricePerUnit { get; set; }
        public string Description { get; set; }

        public virtual ICollection<EService_BDetail> EService_BDetails { get; set; }
    }
}