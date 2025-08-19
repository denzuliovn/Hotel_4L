using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestBDetailsController : ControllerBase
    {
        private readonly IGuestBDetailService _guestBDetailService;

        public GuestBDetailsController(IGuestBDetailService guestBDetailService)
        {
            _guestBDetailService = guestBDetailService;
        }

        // GET: api/GuestBDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Guest_BDetail>>> GetGuestBDetails()
        {
            var guestBDetails = _guestBDetailService.GetGuestBDetails();
            return Ok(guestBDetails);
        }

        // GET: api/GuestBDetails/DET123/GST456
        [HttpGet("{detailId}/{guestId}")]
        public async Task<ActionResult<Guest_BDetail>> GetGuestBDetail(string detailId, string guestId)
        {
            var guestBDetail = _guestBDetailService.GetGuestBDetailById(detailId, guestId);
            if (guestBDetail == null)
            {
                return NotFound($"Guest_BDetail with DetailID '{detailId}' and GuestID '{guestId}' not found.");
            }
            return Ok(guestBDetail);
        }

        // POST: api/GuestBDetails
        [HttpPost]
        public async Task<ActionResult<Guest_BDetail>> PostGuestBDetail([FromBody] GuestBDetailDTO guestBDetailDto)
        {
            if (guestBDetailDto == null || string.IsNullOrEmpty(guestBDetailDto.DetailID) || string.IsNullOrEmpty(guestBDetailDto.GuestID))
            {
                return BadRequest("DetailID and GuestID are required.");
            }

            var guestBDetail = new Guest_BDetail
            {
                DetailID = guestBDetailDto.DetailID,
                GuestID = guestBDetailDto.GuestID
            };

            try
            {
                _guestBDetailService.SaveGuestBDetail(guestBDetail);
                return CreatedAtAction(nameof(GetGuestBDetail), new { detailId = guestBDetail.DetailID, guestId = guestBDetail.GuestID }, guestBDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Guest_BDetail: {ex.Message}");
            }
        }

        // PUT: api/GuestBDetails/DET123/GST456
        [HttpPut("{detailId}/{guestId}")]
        public async Task<IActionResult> PutGuestBDetail(string detailId, string guestId, [FromBody] GuestBDetailDTO guestBDetailDto)
        {
            if (guestBDetailDto == null)
            {
                return BadRequest("Guest_BDetail data is required.");
            }

            var existingGuestBDetail = _guestBDetailService.GetGuestBDetailById(detailId, guestId);
            if (existingGuestBDetail == null)
            {
                return NotFound($"Guest_BDetail with DetailID '{detailId}' and GuestID '{guestId}' not found.");
            }

            // If changing the key fields, it’s effectively a new record (delete old, insert new)
            if ((guestBDetailDto.DetailID != null && guestBDetailDto.DetailID != existingGuestBDetail.DetailID) ||
                (guestBDetailDto.GuestID != null && guestBDetailDto.GuestID != existingGuestBDetail.GuestID))
            {
                var newGuestBDetail = new Guest_BDetail
                {
                    DetailID = guestBDetailDto.DetailID != null ? guestBDetailDto.DetailID : existingGuestBDetail.DetailID,
                    GuestID = guestBDetailDto.GuestID != null ? guestBDetailDto.GuestID : existingGuestBDetail.GuestID
                };

                try
                {
                    _guestBDetailService.DeleteGuestBDetail(existingGuestBDetail);
                    _guestBDetailService.SaveGuestBDetail(newGuestBDetail);
                    return NoContent();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Failed to update Guest_BDetail: {ex.Message}");
                }
            }

            return NoContent(); // No changes if key fields are the same (no other fields to update)
        }

        // DELETE: api/GuestBDetails/DET123/GST456
        [HttpDelete("{detailId}/{guestId}")]
        public async Task<IActionResult> DeleteGuestBDetail(string detailId, string guestId)
        {
            var guestBDetail = _guestBDetailService.GetGuestBDetailById(detailId, guestId);
            if (guestBDetail == null)
            {
                return NotFound($"Guest_BDetail with DetailID '{detailId}' and GuestID '{guestId}' not found.");
            }

            try
            {
                _guestBDetailService.DeleteGuestBDetail(guestBDetail);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Guest_BDetail: {ex.Message}");
            }
        }
    }
}