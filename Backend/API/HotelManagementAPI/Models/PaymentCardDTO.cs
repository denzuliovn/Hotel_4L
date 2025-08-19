using System;

namespace HotelManagementAPI.Models
{
    public class PaymentCardDTO
    {
        public string? PAN { get; set; }
        public string? CardHolder { get; set; }
        public string? Bank { get; set; }
        public DateTime? ExpireDate { get; set; }
        public string? CustomerID { get; set; }
    }
}