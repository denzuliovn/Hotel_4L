using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            var bookings = _bookingService.GetBookings();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(string id)
        {
            var booking = _bookingService.GetBookingById(id);
            if (booking == null)
            {
                return NotFound();
            }
            return Ok(booking);
        }

        [HttpPost]
        public async Task<ActionResult<Booking>> PostBooking([FromBody] BookingDTO bookingDto)
        {
            if (bookingDto == null || string.IsNullOrEmpty(bookingDto.BookingID) || 
                string.IsNullOrEmpty(bookingDto.CustomerID) || string.IsNullOrEmpty(bookingDto.EmployeeID))
            {
                return BadRequest("BookingID, CustomerID, and EmployeeID are required.");
            }

            var booking = new Booking
            {
                BookingID = bookingDto.BookingID,
                BookingTime = bookingDto.BookingTime ?? DateTime.Now,
                TotalAmount = bookingDto.TotalAmount ?? 0,
                BookingStatus = bookingDto.BookingStatus ?? "Pending",
                PaymentStatus = bookingDto.PaymentStatus ?? false,
                PaymentID = bookingDto.PaymentID,
                CustomerID = bookingDto.CustomerID,
                EmployeeID = bookingDto.EmployeeID
            };

            try
            {
                _bookingService.SaveBooking(booking);
                return CreatedAtAction(nameof(GetBooking), new { id = booking.BookingID }, booking);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Booking: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBooking(string id, [FromBody] BookingDTO bookingDto)
        {
            if (bookingDto == null)
            {
                return BadRequest("Booking data is required.");
            }

            var existingBooking = _bookingService.GetBookingById(id);
            if (existingBooking == null)
            {
                return NotFound($"Booking with ID '{id}' not found.");
            }

            existingBooking.BookingTime = bookingDto.BookingTime ?? existingBooking.BookingTime;
            existingBooking.TotalAmount = bookingDto.TotalAmount ?? existingBooking.TotalAmount;
            existingBooking.BookingStatus = bookingDto.BookingStatus ?? existingBooking.BookingStatus;
            existingBooking.PaymentStatus = bookingDto.PaymentStatus ?? existingBooking.PaymentStatus;
            existingBooking.PaymentID = bookingDto.PaymentID ?? existingBooking.PaymentID;
            existingBooking.CustomerID = bookingDto.CustomerID ?? existingBooking.CustomerID;
            existingBooking.EmployeeID = bookingDto.EmployeeID ?? existingBooking.EmployeeID;

            try
            {
                _bookingService.UpdateBooking(existingBooking);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update Booking: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(string id)
        {
            var booking = _bookingService.GetBookingById(id);
            if (booking == null)
            {
                return NotFound($"Booking with ID '{id}' not found.");
            }

            try
            {
                _bookingService.DeleteBooking(booking);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Booking: {ex.Message}");
            }
        }
    }
}