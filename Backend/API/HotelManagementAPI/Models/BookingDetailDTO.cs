namespace HotelManagementAPI.Models
{
    public class BookingDetailDTO
    {
        public string? DetailID { get; set; }
        public DateTime? CheckinDate { get; set; }
        public DateTime? CheckoutDate { get; set; }
        public string? DetailStatus { get; set; }
        public double? PricePerDay { get; set; }
        public double? TotalPrice { get; set; }
        public string? BookingID { get; set; }
        public string? RoomID { get; set; }
    }
}