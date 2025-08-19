using System;

namespace HotelManagementAPI.Models
{
    public class ManagerDTO
    {
        public string? ManagerID { get; set; }
        public string? MName { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? HireDate { get; set; }
        public double? Salary { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}