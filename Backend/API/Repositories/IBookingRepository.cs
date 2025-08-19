using BusinessObjects.Entities;

namespace Repositories
{
    public interface IBookingRepository
    {
        List<Booking> GetBookings();
        Booking GetBookingById(string id);
        void SaveBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(Booking booking);
    }
}