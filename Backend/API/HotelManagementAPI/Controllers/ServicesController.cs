using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServicesService _servicesService;

        public ServicesController(IServicesService servicesService)
        {
            _servicesService = servicesService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BusinessObjects.Entities.Services>>> GetServices()
        {
            var services = _servicesService.GetServices();
            return Ok(services);
        }

        [HttpGet("{rTypeId}/{serviceName}")]
        public async Task<ActionResult<BusinessObjects.Entities.Services>> GetService(string rTypeId, string serviceName)
        {
            var service = _servicesService.GetServiceById(rTypeId, serviceName);
            if (service == null)
            {
                return NotFound();
            }
            return Ok(service);
        }

        [HttpPost]
        public async Task<ActionResult<BusinessObjects.Entities.Services>> PostService([FromBody] ServicesDTO serviceDto)
        {
            if (serviceDto == null || string.IsNullOrEmpty(serviceDto.RTypeID) || string.IsNullOrEmpty(serviceDto.ServiceName))
            {
                return BadRequest("RTypeID and ServiceName are required.");
            }

            var service = new BusinessObjects.Entities.Services
            {
                RTypeID = serviceDto.RTypeID,
                ServiceName = serviceDto.ServiceName
            };

            try
            {
                _servicesService.SaveService(service);
                return CreatedAtAction(nameof(GetService), new { rTypeId = service.RTypeID, serviceName = service.ServiceName }, service);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Service: {ex.Message}");
            }
        }

        // [HttpPut("{rTypeId}/{serviceName}")]
        // public async Task<IActionResult> PutService(string rTypeId, string serviceName, [FromBody] ServicesDTO serviceDto)
        // {
        //     if (serviceDto == null || string.IsNullOrEmpty(serviceDto.RTypeID) || string.IsNullOrEmpty(serviceDto.ServiceName))
        //     {
        //         return BadRequest("RTypeID and ServiceName are required in the body.");
        //     }

        //     var existingService = _servicesService.GetServiceById(rTypeId, serviceName);
        //     if (existingService == null)
        //     {
        //         return NotFound($"Service with RTypeID '{rTypeId}' and ServiceName '{serviceName}' not found.");
        //     }

        //     try
        //     {
        //         if (serviceDto.RTypeID != rTypeId || serviceDto.ServiceName != serviceName)
        //         {
        //             _servicesService.DeleteService(existingService);
        //             var newService = new BusinessObjects.Entities.Services
        //             {
        //                 RTypeID = serviceDto.RTypeID,
        //                 ServiceName = serviceDto.ServiceName
        //             };
        //             _servicesService.SaveService(newService);
        //         }
        //         return NoContent();
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to update Service: {ex.Message}");
        //     }
        // }

        [HttpDelete("{rTypeId}/{serviceName}")]
        public async Task<IActionResult> DeleteService(string rTypeId, string serviceName)
        {
            var service = _servicesService.GetServiceById(rTypeId, serviceName);
            if (service == null)
            {
                return NotFound($"Service with RTypeID '{rTypeId}' and ServiceName '{serviceName}' not found.");
            }

            try
            {
                _servicesService.DeleteService(service);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Service: {ex.Message}");
            }
        }

        [HttpGet("{rTypeId}")]
        public async Task<ActionResult<IEnumerable<BusinessObjects.Entities.Services>>> GetServicesByRoomType(string rTypeId)
        {
            var services = _servicesService.GetServicesByRoomType(rTypeId);
            if (services == null || !services.Any())
            {
                return NotFound($"No Services found for RoomType '{rTypeId}'.");
            }
            return Ok(services);
        }
    }
}