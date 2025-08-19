using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("PaymentCard", Schema = "public")]
    public class PaymentCard {
        [Key]
        [StringLength(19)]
        public string PAN { get; set; }
        public string CardHolder { get; set; }
        public string Bank { get; set; }
        public DateTime? ExpireDate { get; set; }

        [ForeignKey("Customer")]
        public string CustomerID { get; set; }

        public virtual Customer Customer { get; set; }
    }
}