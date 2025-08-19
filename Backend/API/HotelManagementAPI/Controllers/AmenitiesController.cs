using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmenitiesController : ControllerBase
    {
        private readonly IAmenitiesService _amenitiesService;

        public AmenitiesController(IAmenitiesService amenitiesService)
        {
            _amenitiesService = amenitiesService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Amenities>>> GetAmenities()
        {
            var amenities = _amenitiesService.GetAmenities();
            return Ok(amenities);
        }

        [HttpGet("{rTypeId}/{amenityName}")]
        public async Task<ActionResult<Amenities>> GetAmenity(string rTypeId, string amenityName)
        {
            var amenity = _amenitiesService.GetAmenityById(rTypeId, amenityName);
            if (amenity == null)
            {
                return NotFound();
            }
            return Ok(amenity);
        }

        [HttpPost]
        public async Task<ActionResult<Amenities>> PostAmenity([FromBody] AmenitiesDTO amenityDto)
        {
            if (amenityDto == null || string.IsNullOrEmpty(amenityDto.RTypeID) || string.IsNullOrEmpty(amenityDto.AmenityName))
            {
                return BadRequest("RTypeID and AmenityName are required.");
            }

            var amenity = new Amenities
            {
                RTypeID = amenityDto.RTypeID,
                AmenityName = amenityDto.AmenityName
            };

            try
            {
                _amenitiesService.SaveAmenity(amenity);
                return CreatedAtAction(nameof(GetAmenity), new { rTypeId = amenity.RTypeID, amenityName = amenity.AmenityName }, amenity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Amenity: {ex.Message}");
            }
        }

        // [HttpPut("{rTypeId}/{amenityName}")]
        // public async Task<IActionResult> PutAmenity(string rTypeId, string amenityName, [FromBody] AmenitiesDTO amenityDto)
        // {
        //     if (amenityDto == null)
        //     {
        //         return BadRequest("Amenity data is required.");
        //     }

        //     var existingAmenity = _amenitiesService.GetAmenityById(rTypeId, amenityName);
        //     if (existingAmenity == null)
        //     {
        //         return NotFound($"Amenity with RTypeID '{rTypeId}' and AmenityName '{amenityName}' not found.");
        //     }

        //     // Only update RTypeID if provided (AmenityName can't change as it's part of the key)
        //     existingAmenity.RTypeID = amenityDto.RTypeID ?? existingAmenity.RTypeID;

        //     try
        //     {
        //         _amenitiesService.UpdateAmenity(existingAmenity);
        //         return NoContent();
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to update Amenity: {ex.Message}");
        //     }
        // }

        [HttpDelete("{rTypeId}/{amenityName}")]
        public async Task<IActionResult> DeleteAmenity(string rTypeId, string amenityName)
        {
            var amenity = _amenitiesService.GetAmenityById(rTypeId, amenityName);
            if (amenity == null)
            {
                return NotFound($"Amenity with RTypeID '{rTypeId}' and AmenityName '{amenityName}' not found.");
            }

            try
            {
                _amenitiesService.DeleteAmenity(amenity);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Amenity: {ex.Message}");
            }
        }

        [HttpGet("{rTypeId}")]
        public async Task<ActionResult<IEnumerable<Amenities>>> GetAmenitiesByRoomType(string rTypeId)
        {
            var amenities = _amenitiesService.GetAmenitiesByRoomType(rTypeId);
            if (amenities == null || !amenities.Any())
            {
                return NotFound($"No Amenities found for RoomType '{rTypeId}'.");
            }
            return Ok(amenities);
        }
    }
}