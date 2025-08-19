using BusinessObjects.Entities;
using System;
using System.Collections.Generic;

namespace Services
{
    public interface IShiftService
    {
        List<Shift> GetShifts();
        Shift GetShiftById(DateTime shiftDate, int shiftOrder, string employeeId);
        void SaveShift(Shift shift);
        void UpdateShift(Shift shift);
        void DeleteShift(Shift shift);
    }
}