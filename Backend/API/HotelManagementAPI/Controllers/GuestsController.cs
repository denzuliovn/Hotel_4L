using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestsController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Guest>>> GetGuests()
        {
            var guests = _guestService.GetGuests();
            return Ok(guests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Guest>> GetGuest(string id)
        {
            var guest = _guestService.GetGuestById(id);
            if (guest == null)
            {
                return NotFound();
            }
            return Ok(guest);
        }

        [HttpPost]
        public async Task<ActionResult<Guest>> PostGuest([FromBody] GuestDTO guestDto)
        {
            if (guestDto == null || string.IsNullOrEmpty(guestDto.GuestID))
            {
                return BadRequest("GuestID is required.");
            }

            var guest = new Guest
            {
                GuestID = guestDto.GuestID,
                GName = guestDto.GName ?? "Unknown",
                DOB = guestDto.DOB,
                Guardian = guestDto.Guardian
            };

            try
            {
                _guestService.SaveGuest(guest);
                return CreatedAtAction(nameof(GetGuest), new { id = guest.GuestID }, guest);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Guest: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutGuest(string id, [FromBody] GuestDTO guestDto)
        {
            if (guestDto == null)
            {
                return BadRequest("Guest data is required.");
            }

            var existingGuest = _guestService.GetGuestById(id);
            if (existingGuest == null)
            {
                return NotFound($"Guest with ID '{id}' not found.");
            }

            existingGuest.GName = guestDto.GName ?? existingGuest.GName;
            existingGuest.DOB = guestDto.DOB ?? existingGuest.DOB;
            existingGuest.Guardian = guestDto.Guardian ?? existingGuest.Guardian;

            try
            {
                _guestService.UpdateGuest(existingGuest);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update Guest: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(string id)
        {
            var guest = _guestService.GetGuestById(id);
            if (guest == null)
            {
                return NotFound($"Guest with ID '{id}' not found.");
            }

            try
            {
                _guestService.DeleteGuest(guest);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Guest: {ex.Message}");
            }
        }
    }
}