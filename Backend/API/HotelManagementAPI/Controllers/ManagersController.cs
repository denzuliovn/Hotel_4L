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
    public class ManagersController : ControllerBase
    {
        private readonly IManagerService _managerService;

        public ManagersController(IManagerService managerService)
        {
            _managerService = managerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manager>>> GetManagers()
        {
            var managers = _managerService.GetManagers();
            return Ok(managers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Manager>> GetManager(string id)
        {
            var manager = _managerService.GetManagerById(id);
            if (manager == null)
            {
                return NotFound($"Manager with ID '{id}' not found.");
            }
            return Ok(manager);
        }

        [HttpPost]
        public async Task<ActionResult<Manager>> PostManager([FromBody] ManagerDTO managerDto)
        {
            if (managerDto == null || string.IsNullOrEmpty(managerDto.ManagerID))
            {
                return BadRequest("ManagerID is required.");
            }
            if (managerDto.ManagerID.Length > 9)
            {
                return BadRequest("ManagerID must be 9 characters or less.");
            }

            var manager = new Manager
            {
                ManagerID = managerDto.ManagerID,
                MName = managerDto.MName ?? throw new ArgumentNullException(nameof(managerDto.MName), "MName is required."),
                DOB = managerDto.DOB,
                HireDate = managerDto.HireDate ?? DateTime.Now,
                Salary = managerDto.Salary != null ? managerDto.Salary.Value : 0.0,
                Email = managerDto.Email ?? throw new ArgumentNullException(nameof(managerDto.Email), "Email is required."),
                Phone = managerDto.Phone ?? throw new ArgumentNullException(nameof(managerDto.Phone), "Phone is required."),
                Employees = new List<Employee>()
            };

            try
            {
                _managerService.SaveManager(manager);
                return CreatedAtAction(nameof(GetManager), new { id = manager.ManagerID }, manager);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Manager: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutManager(string id, [FromBody] ManagerDTO managerDto)
        {
            if (managerDto == null)
            {
                return BadRequest("Manager data is required.");
            }

            var existingManager = _managerService.GetManagerById(id);
            if (existingManager == null)
            {
                return NotFound($"Manager with ID '{id}' not found.");
            }

            existingManager.MName = managerDto.MName != null ? managerDto.MName : existingManager.MName;
            existingManager.DOB = managerDto.DOB != null ? managerDto.DOB.Value : existingManager.DOB;
            existingManager.HireDate = managerDto.HireDate != null ? managerDto.HireDate.Value : existingManager.HireDate;
            existingManager.Salary = managerDto.Salary != null ? managerDto.Salary.Value : (existingManager.Salary != null ? existingManager.Salary.Value : 0.0);
            existingManager.Email = managerDto.Email != null ? managerDto.Email : existingManager.Email;
            existingManager.Phone = managerDto.Phone != null ? managerDto.Phone : existingManager.Phone;

            try
            {
                _managerService.UpdateManager(existingManager);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update Manager: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteManager(string id)
        {
            var manager = _managerService.GetManagerById(id);
            if (manager == null)
            {
                return NotFound($"Manager with ID '{id}' not found.");
            }

            try
            {
                _managerService.DeleteManager(manager);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Manager: {ex.Message}");
            }
        }
    }
}