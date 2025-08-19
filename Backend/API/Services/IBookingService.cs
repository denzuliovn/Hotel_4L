using BusinessObjects.Entities;

namespace Services
{
    public interface IBookingService
    {
        List<Booking> GetBookings();
        Booking GetBookingById(string id);
        void SaveBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(Booking booking);
    }
}