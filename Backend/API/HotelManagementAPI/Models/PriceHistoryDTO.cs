namespace HotelManagementAPI.Models
{
    public class PriceHistoryDTO
    {
        public int? ID { get; set; }
        public string? RoomID { get; set; }
        public DateTime? Date { get; set; }
        public double? Price { get; set; }
    }
}