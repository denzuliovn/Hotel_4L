using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class BookingRepository : IBookingRepository
    {
        public List<Booking> GetBookings() => BookingDAO.GetBookings();

        public Booking GetBookingById(string id) => BookingDAO.GetBookingById(id);

        public void SaveBooking(Booking booking) => BookingDAO.SaveBooking(booking);

        public void UpdateBooking(Booking booking) => BookingDAO.UpdateBooking(booking);

        public void DeleteBooking(Booking booking) => BookingDAO.DeleteBooking(booking);
    }
}