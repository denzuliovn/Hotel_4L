namespace HotelManagementAPI.Models
{
    public class RoomTypeDTO
    {
        public string? RTypeID { get; set; } // Nullable for PUT, required for POST
        public string? TypeName { get; set; }
        public double? Price { get; set; }
        public int? MaxGuests { get; set; }
        public double? Area { get; set; }
    }
}