using System;

namespace HotelManagementAPI.Models
{
    public class ShiftDTO
    {
        public DateTime? ShiftDate { get; set; }
        public int? ShiftOrder { get; set; }
        public string? EmployeeID { get; set; }
    }
}