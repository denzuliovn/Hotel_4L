using BusinessObjects.Entities;
using DataAccessObjects;
using System;
using System.Collections.Generic;

namespace Repositories
{
    public class ShiftRepository : IShiftRepository
    {
        public List<Shift> GetShifts() => ShiftDAO.GetShifts();
        public Shift GetShiftById(DateTime shiftDate, int shiftOrder, string employeeId) => ShiftDAO.GetShiftById(shiftDate, shiftOrder, employeeId);
        public void SaveShift(Shift shift) => ShiftDAO.SaveShift(shift);
        public void UpdateShift(Shift shift) => ShiftDAO.UpdateShift(shift);
        public void DeleteShift(Shift shift) => ShiftDAO.DeleteShift(shift);
    }
}