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
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            var employees = _employeeService.GetEmployees();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(string id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID '{id}' not found.");
            }
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee([FromBody] EmployeeDTO employeeDto)
        {
            if (employeeDto == null || string.IsNullOrEmpty(employeeDto.EmployeeID))
            {
                return BadRequest("EmployeeID is required.");
            }
            if (employeeDto.EmployeeID.Length > 9)
            {
                return BadRequest("EmployeeID must be 9 characters or less.");
            }

            var employee = new Employee
            {
                EmployeeID = employeeDto.EmployeeID,
                EName = employeeDto.EName ?? throw new ArgumentNullException(nameof(employeeDto.EName), "EName is required."),
                DOB = employeeDto.DOB,
                HireDate = employeeDto.HireDate ?? DateTime.Now,
                Salary = employeeDto.Salary != null ? employeeDto.Salary.Value : 0.0,
                Email = employeeDto.Email ?? throw new ArgumentNullException(nameof(employeeDto.Email), "Email is required."),
                Phone = employeeDto.Phone ?? throw new ArgumentNullException(nameof(employeeDto.Phone), "Phone is required."),
                ManagerID = employeeDto.ManagerID,
                Shifts = new List<Shift>()
            };

            try
            {
                _employeeService.SaveEmployee(employee);
                return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeID }, employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Employee: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(string id, [FromBody] EmployeeDTO employeeDto)
        {
            if (employeeDto == null)
            {
                return BadRequest("Employee data is required.");
            }

            var existingEmployee = _employeeService.GetEmployeeById(id);
            if (existingEmployee == null)
            {
                return NotFound($"Employee with ID '{id}' not found.");
            }

            existingEmployee.EName = employeeDto.EName != null ? employeeDto.EName : existingEmployee.EName;
            existingEmployee.DOB = employeeDto.DOB != null ? employeeDto.DOB.Value : existingEmployee.DOB;
            existingEmployee.HireDate = employeeDto.HireDate != null ? employeeDto.HireDate.Value : existingEmployee.HireDate;
            existingEmployee.Salary = employeeDto.Salary != null ? employeeDto.Salary.Value : (existingEmployee.Salary != null ? existingEmployee.Salary.Value : 0.0);
            existingEmployee.Email = employeeDto.Email != null ? employeeDto.Email : existingEmployee.Email;
            existingEmployee.Phone = employeeDto.Phone != null ? employeeDto.Phone : existingEmployee.Phone;
            existingEmployee.ManagerID = employeeDto.ManagerID != null ? employeeDto.ManagerID : existingEmployee.ManagerID;

            try
            {
                _employeeService.UpdateEmployee(existingEmployee);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update Employee: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(string id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID '{id}' not found.");
            }

            try
            {
                _employeeService.DeleteEmployee(employee);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Employee: {ex.Message}");
            }
        }
    }
}