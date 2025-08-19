using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class BookingDetailDAO
    {
        public static List<BookingDetail> GetBookingDetails()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.BookingDetails
                    .Include(bd => bd.Booking)
                    .Include(bd => bd.Room)
                    .Include(bd => bd.Guest_BDetails)
                    .Include(bd => bd.EService_BDetails)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static BookingDetail GetBookingDetailById(string id)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.BookingDetails
                    .Include(bd => bd.Booking)
                    .Include(bd => bd.Room)
                    .Include(bd => bd.Guest_BDetails)
                    .Include(bd => bd.EService_BDetails)
                    .FirstOrDefault(bd => bd.DetailID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveBookingDetail(BookingDetail bookingDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var booking = context.Bookings.Find(bookingDetail.BookingID);
                var room = context.Rooms.Find(bookingDetail.RoomID);
                if (booking == null)
                    throw new Exception($"Booking with ID '{bookingDetail.BookingID}' not found.");
                if (room == null)
                    throw new Exception($"Room with ID '{bookingDetail.RoomID}' not found.");
                bookingDetail.Booking = booking;
                bookingDetail.Room = room;
                context.BookingDetails.Add(bookingDetail);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateBookingDetail(BookingDetail bookingDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingDetail = context.BookingDetails.FirstOrDefault(bd => bd.DetailID == bookingDetail.DetailID);
                if (existingDetail != null)
                {
                    existingDetail.CheckinDate = bookingDetail.CheckinDate;
                    existingDetail.CheckoutDate = bookingDetail.CheckoutDate;
                    existingDetail.DetailStatus = bookingDetail.DetailStatus;
                    existingDetail.PricePerDay = bookingDetail.PricePerDay;
                    existingDetail.TotalPrice = bookingDetail.TotalPrice;

                    if (bookingDetail.BookingID != existingDetail.BookingID)
                    {
                        var booking = context.Bookings.Find(bookingDetail.BookingID);
                        if (booking == null)
                            throw new Exception($"Booking with ID '{bookingDetail.BookingID}' not found.");
                        existingDetail.BookingID = bookingDetail.BookingID;
                        existingDetail.Booking = booking;
                    }

                    if (bookingDetail.RoomID != existingDetail.RoomID)
                    {
                        var room = context.Rooms.Find(bookingDetail.RoomID);
                        if (room == null)
                            throw new Exception($"Room with ID '{bookingDetail.RoomID}' not found.");
                        existingDetail.RoomID = bookingDetail.RoomID;
                        existingDetail.Room = room;
                    }

                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"BookingDetail with ID '{bookingDetail.DetailID}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteBookingDetail(BookingDetail bookingDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingDetail = context.BookingDetails.FirstOrDefault(bd => bd.DetailID == bookingDetail.DetailID);
                if (existingDetail != null)
                {
                    context.BookingDetails.Remove(existingDetail);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}