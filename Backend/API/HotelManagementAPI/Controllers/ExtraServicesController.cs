using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExtraServicesController : ControllerBase
    {
        private readonly IExtraServiceService _extraServiceService;

        public ExtraServicesController(IExtraServiceService extraServiceService)
        {
            _extraServiceService = extraServiceService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExtraService>>> GetExtraServices()
        {
            var extraServices = _extraServiceService.GetExtraServices();
            return Ok(extraServices);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExtraService>> GetExtraService(string id)
        {
            var extraService = _extraServiceService.GetExtraServiceById(id);
            if (extraService == null)
            {
                return NotFound();
            }
            return Ok(extraService);
        }

        [HttpPost]
        public async Task<ActionResult<ExtraService>> PostExtraService([FromBody] ExtraServiceDTO extraServiceDto)
        {
            if (extraServiceDto == null || string.IsNullOrEmpty(extraServiceDto.EServiceID))
            {
                return BadRequest("EServiceID is required.");
            }

            var extraService = new ExtraService
            {
                EServiceID = extraServiceDto.EServiceID,
                ESName = extraServiceDto.ESName ?? "Unnamed Service",
                ESType = extraServiceDto.ESType,
                Unit = extraServiceDto.Unit ?? "Unit",
                PricePerUnit = extraServiceDto.PricePerUnit ?? 0,
                Description = extraServiceDto.Description ?? "No description"
            };

            try
            {
                _extraServiceService.SaveExtraService(extraService);
                return CreatedAtAction(nameof(GetExtraService), new { id = extraService.EServiceID }, extraService);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save ExtraService: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutExtraService(string id, [FromBody] ExtraServiceDTO extraServiceDto)
        {
            if (extraServiceDto == null)
            {
                return BadRequest("ExtraService data is required.");
            }

            var existingExtraService = _extraServiceService.GetExtraServiceById(id);
            if (existingExtraService == null)
            {
                return NotFound($"ExtraService with ID '{id}' not found.");
            }

            existingExtraService.ESName = extraServiceDto.ESName ?? existingExtraService.ESName;
            existingExtraService.ESType = extraServiceDto.ESType ?? existingExtraService.ESType;
            existingExtraService.Unit = extraServiceDto.Unit ?? existingExtraService.Unit;
            existingExtraService.PricePerUnit = extraServiceDto.PricePerUnit ?? existingExtraService.PricePerUnit;
            existingExtraService.Description = extraServiceDto.Description ?? existingExtraService.Description;

            try
            {
                _extraServiceService.UpdateExtraService(existingExtraService);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update ExtraService: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExtraService(string id)
        {
            var extraService = _extraServiceService.GetExtraServiceById(id);
            if (extraService == null)
            {
                return NotFound($"ExtraService with ID '{id}' not found.");
            }

            try
            {
                _extraServiceService.DeleteExtraService(extraService);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete ExtraService: {ex.Message}");
            }
        }
    }
}