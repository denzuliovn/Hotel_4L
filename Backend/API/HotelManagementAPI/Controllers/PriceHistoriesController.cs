using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceHistoriesController : ControllerBase
    {
        private readonly IPriceHistoryService _priceHistoryService;

        public PriceHistoriesController(IPriceHistoryService priceHistoryService)
        {
            _priceHistoryService = priceHistoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PriceHistory>>> GetPriceHistories()
        {
            var priceHistories = _priceHistoryService.GetPriceHistories();
            return Ok(priceHistories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PriceHistory>> GetPriceHistory(int id)
        {
            var priceHistory = _priceHistoryService.GetPriceHistoryById(id);
            if (priceHistory == null)
            {
                return NotFound();
            }
            return Ok(priceHistory);
        }

        [HttpGet("room/{roomId}")]
        public async Task<ActionResult<IEnumerable<PriceHistory>>> GetPriceHistoriesByRoomId(string roomId)
        {
            var priceHistories = _priceHistoryService.GetPriceHistoriesByRoomId(roomId);
            if (priceHistories == null || !priceHistories.Any())
            {
                return NotFound($"No price history found for RoomID '{roomId}'.");
            }
            return Ok(priceHistories);
        }

        // [HttpPost]
        // public async Task<ActionResult<PriceHistory>> PostPriceHistory([FromBody] PriceHistoryDTO priceHistoryDto)
        // {
        //     if (priceHistoryDto == null || string.IsNullOrEmpty(priceHistoryDto.RoomID))
        //     {
        //         return BadRequest("RoomID is required.");
        //     }

        //     var priceHistory = new PriceHistory
        //     {
        //         RoomID = priceHistoryDto.RoomID,
        //         Date = priceHistoryDto.Date ?? DateTime.Now,
        //         Price = priceHistoryDto.Price ?? 0
        //     };

        //     try
        //     {
        //         _priceHistoryService.SavePriceHistory(priceHistory);
        //         return CreatedAtAction(nameof(GetPriceHistory), new { id = priceHistory.ID }, priceHistory);
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to save PriceHistory: {ex.Message}");
        //     }
        // }

        // [HttpPut("{id}")]
        // public async Task<IActionResult> PutPriceHistory(int id, [FromBody] PriceHistoryDTO priceHistoryDto)
        // {
        //     if (priceHistoryDto == null)
        //     {
        //         return BadRequest("PriceHistory data is required.");
        //     }

        //     var existingPriceHistory = _priceHistoryService.GetPriceHistoryById(id);
        //     if (existingPriceHistory == null)
        //     {
        //         return NotFound($"PriceHistory with ID '{id}' not found.");
        //     }

        //     existingPriceHistory.Date = priceHistoryDto.Date ?? existingPriceHistory.Date;
        //     existingPriceHistory.Price = priceHistoryDto.Price ?? existingPriceHistory.Price;
        //     existingPriceHistory.RoomID = priceHistoryDto.RoomID ?? existingPriceHistory.RoomID;

        //     try
        //     {
        //         _priceHistoryService.UpdatePriceHistory(existingPriceHistory);
        //         return NoContent();
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to update PriceHistory: {ex.Message}");
        //     }
        // }

        // [HttpDelete("{id}")]
        // public async Task<IActionResult> DeletePriceHistory(int id)
        // {
        //     var priceHistory = _priceHistoryService.GetPriceHistoryById(id);
        //     if (priceHistory == null)
        //     {
        //         return NotFound($"PriceHistory with ID '{id}' not found.");
        //     }

        //     try
        //     {
        //         _priceHistoryService.DeletePriceHistory(priceHistory);
        //         return NoContent();
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to delete PriceHistory: {ex.Message}");
        //     }
        // }
    }
}