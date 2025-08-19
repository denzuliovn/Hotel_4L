using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public List<Booking> GetBookings() => _bookingRepository.GetBookings();

        public Booking GetBookingById(string id) => _bookingRepository.GetBookingById(id);

        public void SaveBooking(Booking booking) => _bookingRepository.SaveBooking(booking);

        public void UpdateBooking(Booking booking) => _bookingRepository.UpdateBooking(booking);

        public void DeleteBooking(Booking booking) => _bookingRepository.DeleteBooking(booking);
    }
}