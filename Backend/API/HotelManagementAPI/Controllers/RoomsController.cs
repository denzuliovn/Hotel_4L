using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;

        public RoomsController(IRoomService roomService, IRoomTypeService roomTypeService)
        {
            _roomService = roomService;
            _roomTypeService = roomTypeService;
        }

        // GET: api/Rooms
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
        {
            var rooms = _roomService.GetRooms();
            return Ok(rooms);
        }

        // GET: api/Rooms/101A
        [HttpGet("{id}")]
        public async Task<ActionResult<Room>> GetRoom(string id)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null)
            {
                return NotFound();
            }
            return Ok(room);
        }

        // POST: api/Rooms
        [HttpPost]
        public async Task<ActionResult<Room>> PostRoom([FromBody] RoomDTO roomDto)
        {
            // Validate input
            if (roomDto == null || string.IsNullOrEmpty(roomDto.RoomID) || string.IsNullOrEmpty(roomDto.RTypeID))
            {
                return BadRequest("RoomID and RTypeID are required.");
            }

            // Fetch the existing RoomType
            var existingRoomType = _roomTypeService.GetRoomTypeById(roomDto.RTypeID);
            if (existingRoomType == null)
            {
                return BadRequest($"RoomType with ID '{roomDto.RTypeID}' does not exist.");
            }

            // Map DTO to Room entity
            var room = new Room
            {
                RoomID = roomDto.RoomID,
                RoomStatus = roomDto.RoomStatus ?? "Available", // Default if null
                RTypeID = roomDto.RTypeID,
                RoomType = existingRoomType,                    // Set required RoomType
                BookingDetails = new List<BookingDetail>()      // Set required BookingDetails
            };

            try
            {
                _roomService.SaveRoom(room);
                return CreatedAtAction(nameof(GetRoom), new { id = room.RoomID }, room);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save room: {ex.Message} - Inner Exception: {ex.InnerException?.Message}");
            }
        }

        // PUT: api/Rooms/101A
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRoom(string id, [FromBody] RoomDTO roomDto)
        {
            if (roomDto == null)
            {
                return BadRequest("Room data is required.");
            }

            var existingRoom = _roomService.GetRoomById(id);
            if (existingRoom == null)
            {
                return NotFound($"Room with ID '{id}' not found.");
            }

            // Apply partial updates
            existingRoom.RoomStatus = roomDto.RoomStatus ?? existingRoom.RoomStatus;
            if (roomDto.RTypeID != null && roomDto.RTypeID != existingRoom.RTypeID)
            {
                var newRoomType = _roomTypeService.GetRoomTypeById(roomDto.RTypeID);
                if (newRoomType == null)
                {
                    return BadRequest($"RoomType with ID '{roomDto.RTypeID}' does not exist.");
                }
                existingRoom.RTypeID = roomDto.RTypeID;
                existingRoom.RoomType = newRoomType;
            }

            try
            {
                _roomService.UpdateRoom(existingRoom);
                return NoContent(); // Ensure 204
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update room: {ex.Message}");
            }
        }

        // DELETE: api/Rooms/101A
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(string id)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null)
            {
                return NotFound();
            }
            _roomService.DeleteRoom(room);
            return NoContent();
        }
    }
}