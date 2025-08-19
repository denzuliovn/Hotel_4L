using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class BookingDAO
    {
        public static List<Booking> GetBookings()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Bookings
                    .Include(b => b.Payment)
                    .Include(b => b.Customer)
                    .Include(b => b.Employee)
                    .Include(b => b.BookingDetails)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Booking GetBookingById(string id)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Bookings
                    .Include(b => b.Payment)
                    .Include(b => b.Customer)
                    .Include(b => b.Employee)
                    .Include(b => b.BookingDetails)
                    .FirstOrDefault(b => b.BookingID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveBooking(Booking booking)
        {
            try
            {
                using var context = new HotelDbContext();
                var customer = context.Customers.Find(booking.CustomerID);
                var employee = context.Employees.Find(booking.EmployeeID);
                if (customer == null)
                    throw new Exception($"Customer with ID '{booking.CustomerID}' not found.");
                if (employee == null)
                    throw new Exception($"Employee with ID '{booking.EmployeeID}' not found.");
                if (booking.PaymentID != null)
                {
                    var payment = context.Payments.Find(booking.PaymentID);
                    if (payment == null)
                        throw new Exception($"Payment with ID '{booking.PaymentID}' not found.");
                    booking.Payment = payment;
                }
                booking.Customer = customer;
                booking.Employee = employee;
                context.Bookings.Add(booking);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateBooking(Booking booking)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingBooking = context.Bookings.FirstOrDefault(b => b.BookingID == booking.BookingID);
                if (existingBooking != null)
                {
                    existingBooking.BookingTime = booking.BookingTime;
                    existingBooking.TotalAmount = booking.TotalAmount;
                    existingBooking.BookingStatus = booking.BookingStatus;
                    existingBooking.PaymentStatus = booking.PaymentStatus;

                    if (booking.PaymentID != existingBooking.PaymentID)
                    {
                        var payment = booking.PaymentID != null ? context.Payments.Find(booking.PaymentID) : null;
                        if (booking.PaymentID != null && payment == null)
                            throw new Exception($"Payment with ID '{booking.PaymentID}' not found.");
                        existingBooking.PaymentID = booking.PaymentID;
                        existingBooking.Payment = payment;
                    }

                    if (booking.CustomerID != existingBooking.CustomerID)
                    {
                        var customer = context.Customers.Find(booking.CustomerID);
                        if (customer == null)
                            throw new Exception($"Customer with ID '{booking.CustomerID}' not found.");
                        existingBooking.CustomerID = booking.CustomerID;
                        existingBooking.Customer = customer;
                    }

                    if (booking.EmployeeID != existingBooking.EmployeeID)
                    {
                        var employee = context.Employees.Find(booking.EmployeeID);
                        if (employee == null)
                            throw new Exception($"Employee with ID '{booking.EmployeeID}' not found.");
                        existingBooking.EmployeeID = booking.EmployeeID;
                        existingBooking.Employee = employee;
                    }

                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"Booking with ID '{booking.BookingID}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteBooking(Booking booking)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingBooking = context.Bookings.FirstOrDefault(b => b.BookingID == booking.BookingID);
                if (existingBooking != null)
                {
                    context.Bookings.Remove(existingBooking);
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