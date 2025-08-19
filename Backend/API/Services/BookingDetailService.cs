using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class BookingDetailService : IBookingDetailService
    {
        private readonly IBookingDetailRepository _bookingDetailRepository;

        public BookingDetailService(IBookingDetailRepository bookingDetailRepository)
        {
            _bookingDetailRepository = bookingDetailRepository;
        }

        public List<BookingDetail> GetBookingDetails() => _bookingDetailRepository.GetBookingDetails();

        public BookingDetail GetBookingDetailById(string id) => _bookingDetailRepository.GetBookingDetailById(id);

        public void SaveBookingDetail(BookingDetail bookingDetail) => _bookingDetailRepository.SaveBookingDetail(bookingDetail);

        public void UpdateBookingDetail(BookingDetail bookingDetail) => _bookingDetailRepository.UpdateBookingDetail(bookingDetail);

        public void DeleteBookingDetail(BookingDetail bookingDetail) => _bookingDetailRepository.DeleteBookingDetail(bookingDetail);
    }
}