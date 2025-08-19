using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingDetailsController : ControllerBase
    {
        private readonly IBookingDetailService _bookingDetailService;

        public BookingDetailsController(IBookingDetailService bookingDetailService)
        {
            _bookingDetailService = bookingDetailService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingDetail>>> GetBookingDetails()
        {
            var bookingDetails = _bookingDetailService.GetBookingDetails();
            return Ok(bookingDetails);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDetail>> GetBookingDetail(string id)
        {
            var bookingDetail = _bookingDetailService.GetBookingDetailById(id);
            if (bookingDetail == null)
            {
                return NotFound();
            }
            return Ok(bookingDetail);
        }

        [HttpPost]
        public async Task<ActionResult<BookingDetail>> PostBookingDetail([FromBody] BookingDetailDTO bookingDetailDto)
        {
            if (bookingDetailDto == null || string.IsNullOrEmpty(bookingDetailDto.DetailID) || 
                string.IsNullOrEmpty(bookingDetailDto.BookingID) || string.IsNullOrEmpty(bookingDetailDto.RoomID))
            {
                return BadRequest("DetailID, BookingID, and RoomID are required.");
            }

            var bookingDetail = new BookingDetail
            {
                DetailID = bookingDetailDto.DetailID,
                CheckinDate = bookingDetailDto.CheckinDate,
                CheckoutDate = bookingDetailDto.CheckoutDate,
                DetailStatus = bookingDetailDto.DetailStatus ?? "Pending",
                PricePerDay = bookingDetailDto.PricePerDay ?? 0,
                TotalPrice = bookingDetailDto.TotalPrice ?? 0,
                BookingID = bookingDetailDto.BookingID,
                RoomID = bookingDetailDto.RoomID
            };

            try
            {
                _bookingDetailService.SaveBookingDetail(bookingDetail);
                return CreatedAtAction(nameof(GetBookingDetail), new { id = bookingDetail.DetailID }, bookingDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save BookingDetail: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBookingDetail(string id, [FromBody] BookingDetailDTO bookingDetailDto)
        {
            if (bookingDetailDto == null)
            {
                return BadRequest("BookingDetail data is required.");
            }

            var existingDetail = _bookingDetailService.GetBookingDetailById(id);
            if (existingDetail == null)
            {
                return NotFound($"BookingDetail with ID '{id}' not found.");
            }

            existingDetail.CheckinDate = bookingDetailDto.CheckinDate ?? existingDetail.CheckinDate;
            existingDetail.CheckoutDate = bookingDetailDto.CheckoutDate ?? existingDetail.CheckoutDate;
            existingDetail.DetailStatus = bookingDetailDto.DetailStatus ?? existingDetail.DetailStatus;
            existingDetail.PricePerDay = bookingDetailDto.PricePerDay ?? existingDetail.PricePerDay;
            existingDetail.TotalPrice = bookingDetailDto.TotalPrice ?? existingDetail.TotalPrice;
            existingDetail.BookingID = bookingDetailDto.BookingID ?? existingDetail.BookingID;
            existingDetail.RoomID = bookingDetailDto.RoomID ?? existingDetail.RoomID;

            try
            {
                _bookingDetailService.UpdateBookingDetail(existingDetail);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update BookingDetail: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookingDetail(string id)
        {
            var bookingDetail = _bookingDetailService.GetBookingDetailById(id);
            if (bookingDetail == null)
            {
                return NotFound($"BookingDetail with ID '{id}' not found.");
            }

            try
            {
                _bookingDetailService.DeleteBookingDetail(bookingDetail);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete BookingDetail: {ex.Message}");
            }
        }
    }
}