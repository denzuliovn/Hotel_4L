using BusinessObjects.Entities;

namespace Repositories
{
    public interface IBookingDetailRepository
    {
        List<BookingDetail> GetBookingDetails();
        BookingDetail GetBookingDetailById(string id);
        void SaveBookingDetail(BookingDetail bookingDetail);
        void UpdateBookingDetail(BookingDetail bookingDetail);
        void DeleteBookingDetail(BookingDetail bookingDetail);
    }
}