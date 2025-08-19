using BusinessObjects.Entities;

namespace Services
{
    public interface IBookingDetailService
    {
        List<BookingDetail> GetBookingDetails();
        BookingDetail GetBookingDetailById(string id);
        void SaveBookingDetail(BookingDetail bookingDetail);
        void UpdateBookingDetail(BookingDetail bookingDetail);
        void DeleteBookingDetail(BookingDetail bookingDetail);
    }
}