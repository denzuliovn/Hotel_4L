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
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftService _shiftService;

        public ShiftsController(IShiftService shiftService)
        {
            _shiftService = shiftService;
        }

        // GET: api/Shifts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Shift>>> GetShifts()
        {
            var shifts = _shiftService.GetShifts();
            return Ok(shifts);
        }

        // GET: api/Shifts/2025-03-28/1/EMP123456
        [HttpGet("{shiftDate}/{shiftOrder}/{employeeId}")]
        public async Task<ActionResult<Shift>> GetShift(DateTime shiftDate, int shiftOrder, string employeeId)
        {
            var shift = _shiftService.GetShiftById(shiftDate, shiftOrder, employeeId);
            if (shift == null)
            {
                return NotFound($"Shift with Date '{shiftDate}', Order '{shiftOrder}', and EmployeeID '{employeeId}' not found.");
            }
            return Ok(shift);
        }

        // POST: api/Shifts
        [HttpPost]
        public async Task<ActionResult<Shift>> PostShift([FromBody] ShiftDTO shiftDto)
        {
            if (shiftDto == null || shiftDto.ShiftDate == null || shiftDto.ShiftOrder == null || string.IsNullOrEmpty(shiftDto.EmployeeID))
            {
                return BadRequest("ShiftDate, ShiftOrder, and EmployeeID are required.");
            }

            var shift = new Shift
            {
                ShiftDate = shiftDto.ShiftDate.Value,
                ShiftOrder = shiftDto.ShiftOrder.Value,
                EmployeeID = shiftDto.EmployeeID
            };

            try
            {
                _shiftService.SaveShift(shift);
                return CreatedAtAction(nameof(GetShift), new { shiftDate = shift.ShiftDate, shiftOrder = shift.ShiftOrder, employeeId = shift.EmployeeID }, shift);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Shift: {ex.Message}");
            }
        }

        // PUT: api/Shifts/2025-03-28/1/EMP123456
        [HttpPut("{shiftDate}/{shiftOrder}/{employeeId}")]
        public async Task<IActionResult> PutShift(DateTime shiftDate, int shiftOrder, string employeeId, [FromBody] ShiftDTO shiftDto)
        {
            if (shiftDto == null)
            {
                return BadRequest("Shift data is required.");
            }

            var existingShift = _shiftService.GetShiftById(shiftDate, shiftOrder, employeeId);
            if (existingShift == null)
            {
                return NotFound($"Shift with Date '{shiftDate}', Order '{shiftOrder}', and EmployeeID '{employeeId}' not found.");
            }

            // If changing the key fields, it’s effectively a new shift (delete old, insert new)
            if (shiftDto.ShiftDate != null && shiftDto.ShiftDate != existingShift.ShiftDate ||
                shiftDto.ShiftOrder != null && shiftDto.ShiftOrder != existingShift.ShiftOrder ||
                shiftDto.EmployeeID != null && shiftDto.EmployeeID != existingShift.EmployeeID)
            {
                var newShift = new Shift
                {
                    ShiftDate = shiftDto.ShiftDate != null ? shiftDto.ShiftDate.Value : existingShift.ShiftDate,
                    ShiftOrder = shiftDto.ShiftOrder != null ? shiftDto.ShiftOrder.Value : existingShift.ShiftOrder,
                    EmployeeID = shiftDto.EmployeeID != null ? shiftDto.EmployeeID : existingShift.EmployeeID
                };

                try
                {
                    _shiftService.DeleteShift(existingShift);
                    _shiftService.SaveShift(newShift);
                    return NoContent();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Failed to update Shift: {ex.Message}");
                }
            }

            return NoContent(); // No changes if key fields are the same (no other fields to update)
        }

        // DELETE: api/Shifts/2025-03-28/1/EMP123456
        [HttpDelete("{shiftDate}/{shiftOrder}/{employeeId}")]
        public async Task<IActionResult> DeleteShift(DateTime shiftDate, int shiftOrder, string employeeId)
        {
            var shift = _shiftService.GetShiftById(shiftDate, shiftOrder, employeeId);
            if (shift == null)
            {
                return NotFound($"Shift with Date '{shiftDate}', Order '{shiftOrder}', and EmployeeID '{employeeId}' not found.");
            }

            try
            {
                _shiftService.DeleteShift(shift);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Shift: {ex.Message}");
            }
        }
    }
}