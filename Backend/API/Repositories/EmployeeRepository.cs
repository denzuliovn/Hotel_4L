using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public List<Employee> GetEmployees() => EmployeeDAO.GetEmployees();
        public Employee GetEmployeeById(string id) => EmployeeDAO.GetEmployeeById(id);
        public void SaveEmployee(Employee employee) => EmployeeDAO.SaveEmployee(employee);
        public void UpdateEmployee(Employee employee) => EmployeeDAO.UpdateEmployee(employee);
        public void DeleteEmployee(Employee employee) => EmployeeDAO.DeleteEmployee(employee);
    }
}