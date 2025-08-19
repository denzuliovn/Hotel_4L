using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public List<Employee> GetEmployees() => _employeeRepository.GetEmployees();
        public Employee GetEmployeeById(string id) => _employeeRepository.GetEmployeeById(id);
        public void SaveEmployee(Employee employee) => _employeeRepository.SaveEmployee(employee);
        public void UpdateEmployee(Employee employee) => _employeeRepository.UpdateEmployee(employee);
        public void DeleteEmployee(Employee employee) => _employeeRepository.DeleteEmployee(employee);
    }
}