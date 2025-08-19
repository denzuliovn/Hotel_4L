using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class ManagerDAO
    {
        public static List<Manager> GetManagers()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Managers
                    .Include(m => m.Employees)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Manager GetManagerById(string id)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Managers
                    .Include(m => m.Employees)
                    .FirstOrDefault(m => m.ManagerID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveManager(Manager manager)
        {
            try
            {
                using var context = new HotelDbContext();
                context.Managers.Add(manager);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateManager(Manager manager)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingManager = context.Managers
                    .FirstOrDefault(m => m.ManagerID == manager.ManagerID);

                if (existingManager == null)
                {
                    throw new Exception($"Manager with ID '{manager.ManagerID}' not found.");
                }

                existingManager.MName = manager.MName;
                existingManager.DOB = manager.DOB;
                existingManager.HireDate = manager.HireDate;
                existingManager.Salary = manager.Salary;
                existingManager.Email = manager.Email;
                existingManager.Phone = manager.Phone;

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteManager(Manager manager)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingManager = context.Managers
                    .Include(m => m.Employees)
                    .SingleOrDefault(m => m.ManagerID == manager.ManagerID);
                if (existingManager != null)
                {
                    // Handle dependent Employees (e.g., set ManagerID to null or prevent deletion)
                    foreach (var employee in existingManager.Employees)
                    {
                        employee.ManagerID = null;
                        employee.Manager = null;
                    }
                    context.Managers.Remove(existingManager);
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