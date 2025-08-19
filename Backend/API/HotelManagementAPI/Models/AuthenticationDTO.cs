namespace HotelManagementAPI.Models
{
    public class AuthenticationDTO
    {
        public string? Username { get; set; }
        public string? Password { get; set; } // Changed to Password for input clarity
        public string? RoleName { get; set; }
        public bool? Status { get; set; }
    }
}