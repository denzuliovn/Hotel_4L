using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class ShiftDAO
    {
        public static List<Shift> GetShifts()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Shifts
                    .Include(s => s.Employee)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Shift GetShiftById(DateTime shiftDate, int shiftOrder, string employeeId)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Shifts
                    .Include(s => s.Employee)
                    .FirstOrDefault(s => s.ShiftDate == shiftDate && s.ShiftOrder == shiftOrder && s.EmployeeID == employeeId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveShift(Shift shift)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingEmployee = context.Employees.Find(shift.EmployeeID);
                if (existingEmployee == null)
                {
                    throw new Exception("Invalid EmployeeID.");
                }
                shift.Employee = existingEmployee;
                context.Shifts.Add(shift);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateShift(Shift shift)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingShift = context.Shifts
                    .Include(s => s.Employee)
                    .FirstOrDefault(s => s.ShiftDate == shift.ShiftDate && s.ShiftOrder == shift.ShiftOrder && s.EmployeeID == shift.EmployeeID);

                if (existingShift == null)
                {
                    throw new Exception($"Shift with Date '{shift.ShiftDate}', Order '{shift.ShiftOrder}', and EmployeeID '{shift.EmployeeID}' not found.");
                }

                // Since the primary key fields (ShiftDate, ShiftOrder, EmployeeID) are immutable in this design,
                // there are no other fields to update unless additional properties are added to Shift.
                // If EmployeeID needs to change, it’s a delete-and-insert operation due to the composite key.
                if (shift.EmployeeID != existingShift.EmployeeID)
                {
                    var newEmployee = context.Employees.Find(shift.EmployeeID);
                    if (newEmployee == null)
                    {
                        throw new Exception("Invalid EmployeeID.");
                    }
                    existingShift.EmployeeID = shift.EmployeeID;
                    existingShift.Employee = newEmployee;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteShift(Shift shift)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingShift = context.Shifts
                    .SingleOrDefault(s => s.ShiftDate == shift.ShiftDate && s.ShiftOrder == shift.ShiftOrder && s.EmployeeID == shift.EmployeeID);
                if (existingShift != null)
                {
                    context.Shifts.Remove(existingShift);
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