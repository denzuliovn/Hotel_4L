namespace HotelManagementAPI.Models
{
    public class BookingDTO
    {
        public string? BookingID { get; set; }
        public DateTime? BookingTime { get; set; }
        public double? TotalAmount { get; set; }
        public string? BookingStatus { get; set; }
        public bool? PaymentStatus { get; set; }
        public string? PaymentID { get; set; }
        public string? CustomerID { get; set; }
        public string? EmployeeID { get; set; }
    }
}