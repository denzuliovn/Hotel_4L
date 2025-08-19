using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly IRoomTypeService _roomTypeService;
        private readonly IRoomService _roomService;
        private readonly IPriceHistoryService _priceHistoryService;

        public RoomTypesController(IRoomTypeService roomTypeService, IRoomService roomService, IPriceHistoryService priceHistoryService)
        {
            _roomTypeService = roomTypeService;
            _roomService = roomService;
            _priceHistoryService = priceHistoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomType>>> GetRoomTypes()
        {
            var roomTypes = _roomTypeService.GetRoomTypes();
            return Ok(roomTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomType>> GetRoomType(string id)
        {
            var roomType = _roomTypeService.GetRoomTypeById(id);
            if (roomType == null)
            {
                return NotFound();
            }
            return Ok(roomType);
        }

        // [HttpPost]
        // public async Task<ActionResult<RoomType>> PostRoomType([FromBody] RoomTypeDTO roomTypeDto)
        // {
        //     if (roomTypeDto == null || string.IsNullOrEmpty(roomTypeDto.RTypeID))
        //     {
        //         return BadRequest("RTypeID is required.");
        //     }
        //     if (roomTypeDto.RTypeID.Length > 3)
        //     {
        //         return BadRequest("RTypeID must be 3 characters or less.");
        //     }

        //     var roomType = new RoomType
        //     {
        //         RTypeID = roomTypeDto.RTypeID,
        //         TypeName = roomTypeDto.TypeName != null ? roomTypeDto.TypeName : "Unnamed",
        //         Price = roomTypeDto.Price != null ? roomTypeDto.Price.Value : 0.0, // Explicit null check
        //         MaxGuests = roomTypeDto.MaxGuests != null ? roomTypeDto.MaxGuests.Value : 1, // Explicit null check
        //         Area = roomTypeDto.Area != null ? roomTypeDto.Area.Value : 0.0 // Explicit null check
        //     };

        //     try
        //     {
        //         _roomTypeService.SaveRoomType(roomType);
        //         return CreatedAtAction(nameof(GetRoomType), new { id = roomType.RTypeID }, roomType);
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to save RoomType: {ex.Message}");
        //     }
        // }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRoomType(string id, [FromBody] RoomTypeDTO roomTypeDto)
        {
            if (roomTypeDto == null)
            {
                return BadRequest("RoomType data is required.");
            }

            var existingRoomType = _roomTypeService.GetRoomTypeById(id);
            if (existingRoomType == null)
            {
                return NotFound($"RoomType with ID '{id}' not found.");
            }

            var oldPrice = existingRoomType.Price; // double?
            existingRoomType.TypeName = roomTypeDto.TypeName != null ? roomTypeDto.TypeName : existingRoomType.TypeName;
            existingRoomType.Price = roomTypeDto.Price != null ? roomTypeDto.Price.Value : (existingRoomType.Price != null ? existingRoomType.Price.Value : 0.0);
            existingRoomType.MaxGuests = roomTypeDto.MaxGuests != null ? roomTypeDto.MaxGuests.Value : (existingRoomType.MaxGuests != null ? existingRoomType.MaxGuests.Value : 1);
            existingRoomType.Area = roomTypeDto.Area != null ? roomTypeDto.Area.Value : (existingRoomType.Area != null ? existingRoomType.Area.Value : 0.0);

            try
            {
                _roomTypeService.UpdateRoomType(existingRoomType);
                if (oldPrice != existingRoomType.Price) // Comparing double? with double?
                {
                    var rooms = _roomService.GetRooms().Where(r => r.RTypeID == existingRoomType.RTypeID).ToList();
                    foreach (var room in rooms)
                    {
                        var priceHistory = new PriceHistory
                        {
                            RoomID = room.RoomID,
                            Date = DateTime.Now,
                            Price = existingRoomType.Price != null ? existingRoomType.Price.Value : 0.0 // Explicit null check
                        };
                        _priceHistoryService.SavePriceHistory(priceHistory);
                    }
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update RoomType: {ex.Message}");
            }
        }

        // [HttpDelete("{id}")]
        // public async Task<IActionResult> DeleteRoomType(string id)
        // {
        //     var roomType = _roomTypeService.GetRoomTypeById(id);
        //     if (roomType == null)
        //     {
        //         return NotFound();
        //     }
        //     try
        //     {
        //         _roomTypeService.DeleteRoomType(roomType);
        //         return NoContent();
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to delete RoomType: {ex.Message}");
        //     }
        // }
    }
}