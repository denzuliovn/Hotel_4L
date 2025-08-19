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
    public class EServiceBDetailsController : ControllerBase
    {
        private readonly IEServiceBDetailService _eServiceBDetailService;

        public EServiceBDetailsController(IEServiceBDetailService eServiceBDetailService)
        {
            _eServiceBDetailService = eServiceBDetailService;
        }

        // GET: api/EServiceBDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EService_BDetail>>> GetEServiceBDetails()
        {
            var eServiceBDetails = _eServiceBDetailService.GetEServiceBDetails();
            return Ok(eServiceBDetails);
        }

        // GET: api/EServiceBDetails/DET123/ESRV456
        [HttpGet("{detailId}/{eServiceId}")]
        public async Task<ActionResult<EService_BDetail>> GetEServiceBDetail(string detailId, string eServiceId)
        {
            var eServiceBDetail = _eServiceBDetailService.GetEServiceBDetailById(detailId, eServiceId);
            if (eServiceBDetail == null)
            {
                return NotFound($"EService_BDetail with DetailID '{detailId}' and EServiceID '{eServiceId}' not found.");
            }
            return Ok(eServiceBDetail);
        }

        // POST: api/EServiceBDetails
        [HttpPost]
        public async Task<ActionResult<EService_BDetail>> PostEServiceBDetail([FromBody] EServiceBDetailDTO eServiceBDetailDto)
        {
            if (eServiceBDetailDto == null || string.IsNullOrEmpty(eServiceBDetailDto.DetailID) || string.IsNullOrEmpty(eServiceBDetailDto.EServiceID))
            {
                return BadRequest("DetailID and EServiceID are required.");
            }

            var eServiceBDetail = new EService_BDetail
            {
                DetailID = eServiceBDetailDto.DetailID,
                EServiceID = eServiceBDetailDto.EServiceID,
                Quantity = eServiceBDetailDto.Quantity != null ? eServiceBDetailDto.Quantity.Value : 1 // Default to 1 if not provided
            };

            try
            {
                _eServiceBDetailService.SaveEServiceBDetail(eServiceBDetail);
                return CreatedAtAction(nameof(GetEServiceBDetail), new { detailId = eServiceBDetail.DetailID, eServiceId = eServiceBDetail.EServiceID }, eServiceBDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save EService_BDetail: {ex.Message}");
            }
        }

        // PUT: api/EServiceBDetails/DET123/ESRV456
        [HttpPut("{detailId}/{eServiceId}")]
        public async Task<IActionResult> PutEServiceBDetail(string detailId, string eServiceId, [FromBody] EServiceBDetailDTO eServiceBDetailDto)
        {
            if (eServiceBDetailDto == null)
            {
                return BadRequest("EService_BDetail data is required.");
            }

            var existingEServiceBDetail = _eServiceBDetailService.GetEServiceBDetailById(detailId, eServiceId);
            if (existingEServiceBDetail == null)
            {
                return NotFound($"EService_BDetail with DetailID '{detailId}' and EServiceID '{eServiceId}' not found.");
            }

            // Update Quantity if provided
            existingEServiceBDetail.Quantity = eServiceBDetailDto.Quantity != null ? eServiceBDetailDto.Quantity.Value : existingEServiceBDetail.Quantity;

            // If key fields change, it’s a delete-and-insert operation
            if ((eServiceBDetailDto.DetailID != null && eServiceBDetailDto.DetailID != existingEServiceBDetail.DetailID) ||
                (eServiceBDetailDto.EServiceID != null && eServiceBDetailDto.EServiceID != existingEServiceBDetail.EServiceID))
            {
                var newEServiceBDetail = new EService_BDetail
                {
                    DetailID = eServiceBDetailDto.DetailID != null ? eServiceBDetailDto.DetailID : existingEServiceBDetail.DetailID,
                    EServiceID = eServiceBDetailDto.EServiceID != null ? eServiceBDetailDto.EServiceID : existingEServiceBDetail.EServiceID,
                    Quantity = eServiceBDetailDto.Quantity != null ? eServiceBDetailDto.Quantity.Value : existingEServiceBDetail.Quantity
                };

                try
                {
                    _eServiceBDetailService.DeleteEServiceBDetail(existingEServiceBDetail);
                    _eServiceBDetailService.SaveEServiceBDetail(newEServiceBDetail);
                    return NoContent();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Failed to update EService_BDetail: {ex.Message}");
                }
            }

            try
            {
                _eServiceBDetailService.UpdateEServiceBDetail(existingEServiceBDetail);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update EService_BDetail: {ex.Message}");
            }
        }

        // DELETE: api/EServiceBDetails/DET123/ESRV456
        [HttpDelete("{detailId}/{eServiceId}")]
        public async Task<IActionResult> DeleteEServiceBDetail(string detailId, string eServiceId)
        {
            var eServiceBDetail = _eServiceBDetailService.GetEServiceBDetailById(detailId, eServiceId);
            if (eServiceBDetail == null)
            {
                return NotFound($"EService_BDetail with DetailID '{detailId}' and EServiceID '{eServiceId}' not found.");
            }

            try
            {
                _eServiceBDetailService.DeleteEServiceBDetail(eServiceBDetail);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete EService_BDetail: {ex.Message}");
            }
        }
    }
}   