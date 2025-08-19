namespace HotelManagementAPI.Models
{
    public class RegisterRequestDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string RoleName { get; set; } // "employee", "manager", "customer"
        public string Name { get; set; }
        public DateTime? DOB { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string? ManagerID { get; set; }
    }
}