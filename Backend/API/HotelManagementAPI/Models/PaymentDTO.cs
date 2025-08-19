using System;

namespace HotelManagementAPI.Models
{
    public class PaymentDTO
    {
        public string? PaymentID { get; set; }
        public DateTime? PaymentTime { get; set; }
        public string? Method { get; set; }
        public string? Details { get; set; }
        public double? TotalAmount { get; set; }
        public string? PAN { get; set; }
        public string? BookingID { get; set; }
    }
}