using System;

namespace HotelManagementAPI.Models
{
    public class EmployeeDTO
    {
        public string? EmployeeID { get; set; }
        public string? EName { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? HireDate { get; set; }
        public double? Salary { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ManagerID { get; set; }
    }
}