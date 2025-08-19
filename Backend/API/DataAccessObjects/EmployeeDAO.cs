using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class EmployeeDAO
    {
        public static List<Employee> GetEmployees()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Employees
                    .Include(e => e.Manager)
                    .Include(e => e.Shifts)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Employee GetEmployeeById(string id)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Employees
                    .Include(e => e.Manager)
                    .Include(e => e.Shifts)
                    .FirstOrDefault(e => e.EmployeeID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveEmployee(Employee employee)
        {
            try
            {
                using var context = new HotelDbContext();
                if (employee.ManagerID != null)
                {
                    var existingManager = context.Managers.Find(employee.ManagerID);
                    if (existingManager == null)
                    {
                        throw new Exception("Invalid ManagerID.");
                    }
                    employee.Manager = existingManager;
                }
                context.Employees.Add(employee);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateEmployee(Employee employee)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingEmployee = context.Employees
                    .Include(e => e.Manager)
                    .FirstOrDefault(e => e.EmployeeID == employee.EmployeeID);

                if (existingEmployee == null)
                {
                    throw new Exception($"Employee with ID '{employee.EmployeeID}' not found.");
                }

                existingEmployee.EName = employee.EName;
                existingEmployee.DOB = employee.DOB;
                existingEmployee.HireDate = employee.HireDate;
                existingEmployee.Salary = employee.Salary;
                existingEmployee.Email = employee.Email;
                existingEmployee.Phone = employee.Phone;

                if (employee.ManagerID != existingEmployee.ManagerID)
                {
                    var manager = employee.ManagerID != null ? context.Managers.Find(employee.ManagerID) : null;
                    if (employee.ManagerID != null && manager == null)
                    {
                        throw new Exception("Invalid ManagerID.");
                    }
                    existingEmployee.ManagerID = employee.ManagerID;
                    existingEmployee.Manager = manager;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteEmployee(Employee employee)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingEmployee = context.Employees
                    .SingleOrDefault(e => e.EmployeeID == employee.EmployeeID);
                if (existingEmployee != null)
                {
                    context.Employees.Remove(existingEmployee);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}