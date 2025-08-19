using BusinessObjects;
using BusinessObjects.Entities;
using Repositories;
using HotelManagementAPI.Models;
using System.Collections.Generic;
using BCrypt.Net;

namespace Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IAuthenticationRepository _authRepo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IManagerRepository _managerRepo;
        private readonly ICustomerRepository _customerRepo;

        public AuthenticationService(
            IAuthenticationRepository authRepo,
            IEmployeeRepository employeeRepo,
            IManagerRepository managerRepo,
            ICustomerRepository customerRepo)
        {
            _authRepo = authRepo;
            _employeeRepo = employeeRepo;
            _managerRepo = managerRepo;
            _customerRepo = customerRepo;
        }

        public List<Authentication> GetAuthentications() => _authRepo.GetAuthentications();

        public Authentication GetAuthenticationByUsername(string username) => 
            _authRepo.GetAuthenticationByUsername(username);

        public Authentication Login(string username, string password)
        {
            var auth = _authRepo.GetAuthenticationByUsername(username);
            if (auth == null || !auth.Status || !BCrypt.Net.BCrypt.Verify(password, auth.PasswordHash))
            {
                return null;
            }
            return auth;
        }

        public void SaveAuthentication(Authentication authentication)
        {
            authentication.PasswordHash = BCrypt.Net.BCrypt.HashPassword(authentication.PasswordHash);
            _authRepo.SaveAuthentication(authentication);
        }

        public void UpdateAuthentication(Authentication authentication)
        {
            var existingAuth = _authRepo.GetAuthenticationByUsername(authentication.Username);
            if (existingAuth != null && authentication.PasswordHash != existingAuth.PasswordHash)
            {
                authentication.PasswordHash = BCrypt.Net.BCrypt.HashPassword(authentication.PasswordHash);
            }
            _authRepo.UpdateAuthentication(authentication);
        }

        public void DeleteAuthentication(Authentication authentication) => 
            _authRepo.DeleteAuthentication(authentication);

        public void Register(RegisterRequestDTO request)
        {
            // Validate input
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.RoleName))
                throw new ArgumentException("Username, password, and roleName are required.");

            if (_authRepo.GetAuthenticationByUsername(request.Username) != null ||
                _employeeRepo.GetEmployeeById(request.Username) != null ||
                _managerRepo.GetManagerById(request.Username) != null ||
                _customerRepo.GetCustomerById(request.Username) != null)
                throw new InvalidOperationException("Username/ID already exists.");

            var validRoles = new[] { "employee", "manager", "customer" };
            if (!validRoles.Contains(request.RoleName.ToLower()))
                throw new ArgumentException("RoleName must be 'employee', 'manager', or 'customer'.");

            // Create Authentication entity
            var auth = new Authentication
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                RoleName = request.RoleName.ToLower(),
                Status = true
            };

            _authRepo.SaveAuthentication(auth);

            // Create corresponding entity
            switch (request.RoleName.ToLower())
            {
                case "employee":
                    // Use provided ManagerID or default to "man000001"
                    string managerId = string.IsNullOrEmpty(request.ManagerID) ? "man000001" : request.ManagerID;

                    // Validate ManagerID exists
                    if (_managerRepo.GetManagerById(managerId) == null)
                        throw new ArgumentException($"ManagerID '{managerId}' does not exist.");

                    var employee = new Employee
                    {
                        EmployeeID = request.Username,
                        EName = request.Name,
                        DOB = request.DOB,
                        HireDate = DateTime.Now,
                        Salary = 0,
                        Email = request.Email,
                        Phone = request.Phone,
                        ManagerID = managerId // Always a valid ManagerID
                    };
                    _employeeRepo.SaveEmployee(employee);
                    break;

                case "manager":
                    var manager = new Manager
                    {
                        ManagerID = request.Username,
                        MName = request.Name,
                        DOB = request.DOB,
                        HireDate = DateTime.Now,
                        Salary = 0,
                        Email = request.Email,
                        Phone = request.Phone
                    };
                    _managerRepo.SaveManager(manager);
                    break;

                case "customer":
                    var customer = new Customer
                    {
                        CustomerID = request.Username,
                        CName = request.Name,
                        Gender = "Male",
                        Email = request.Email,
                        DOB = request.DOB,
                        Phone = request.Phone,
                        Address = "",
                        IDCard = "",
                        Point = 0,
                        PAN = null
                    };
                    _customerRepo.SaveCustomer(customer);
                    break;
            }
        }
    }
}