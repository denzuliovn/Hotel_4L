using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class BookingDetailRepository : IBookingDetailRepository
    {
        public List<BookingDetail> GetBookingDetails() => BookingDetailDAO.GetBookingDetails();

        public BookingDetail GetBookingDetailById(string id) => BookingDetailDAO.GetBookingDetailById(id);

        public void SaveBookingDetail(BookingDetail bookingDetail) => BookingDetailDAO.SaveBookingDetail(bookingDetail);

        public void UpdateBookingDetail(BookingDetail bookingDetail) => BookingDetailDAO.UpdateBookingDetail(bookingDetail);

        public void DeleteBookingDetail(BookingDetail bookingDetail) => BookingDetailDAO.DeleteBookingDetail(bookingDetail);
    }
}