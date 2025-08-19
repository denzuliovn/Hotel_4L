using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities {
    // [Table("Authentication", Schema = "private")]
    public class Authentication {
        [Key]
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string RoleName { get; set; }
        public bool Status { get; set; }
    }
}