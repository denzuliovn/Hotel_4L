using System;

namespace HotelManagementAPI.Models
{
    public class CustomerDTO
    {
        public string? CustomerID { get; set; }
        public string? CName { get; set; }
        public string? Gender { get; set; }
        public string? Email { get; set; }
        public DateTime? DOB { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? IDCard { get; set; }
        public int? Point { get; set; }
        // Optional PaymentCard fields for creation
        public string? PAN { get; set; }
        public string? CardHolder { get; set; }
        public string? Bank { get; set; }
        public DateTime? ExpireDate { get; set; }
    }
}