using BusinessObjects.Entities;
using Repositories;
using System;
using System.Collections.Generic;

namespace Services
{
    public class ShiftService : IShiftService
    {
        private readonly IShiftRepository _shiftRepository;

        public ShiftService(IShiftRepository shiftRepository)
        {
            _shiftRepository = shiftRepository;
        }

        public List<Shift> GetShifts() => _shiftRepository.GetShifts();
        public Shift GetShiftById(DateTime shiftDate, int shiftOrder, string employeeId) => _shiftRepository.GetShiftById(shiftDate, shiftOrder, employeeId);
        public void SaveShift(Shift shift) => _shiftRepository.SaveShift(shift);
        public void UpdateShift(Shift shift) => _shiftRepository.UpdateShift(shift);
        public void DeleteShift(Shift shift) => _shiftRepository.DeleteShift(shift);
    }
}