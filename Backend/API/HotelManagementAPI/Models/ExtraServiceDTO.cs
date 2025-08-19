namespace HotelManagementAPI.Models
{
    public class ExtraServiceDTO
    {
        public string? EServiceID { get; set; }
        public string? ESName { get; set; }
        public string? ESType { get; set; }
        public string? Unit { get; set; }
        public double? PricePerUnit { get; set; }
        public string? Description { get; set; }
    }
}