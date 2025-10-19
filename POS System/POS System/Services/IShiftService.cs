using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Data.Entities;

namespace POS_System.Services;

public interface IShiftService
{
    Task<IEnumerable<Shift>> GetAllShiftsAsync();
    Task<Shift?> GetShiftByIdAsync(int id);
    Task<IEnumerable<Shift>> GetShiftsByEmployeeAsync(int employeeId);
    Task<IEnumerable<Shift>> GetShiftsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Shift> CreateShiftAsync(Shift shift);
    Task<Shift> UpdateShiftAsync(Shift shift);
    Task<bool> DeleteShiftAsync(int id);
    Task<Shift?> StartShiftAsync(int employeeId);
    Task<Shift?> EndShiftAsync(int shiftId);
    Task<Shift?> GetActiveShiftByEmployeeAsync(int employeeId);
    Task UpdateShiftPerformanceAsync(int shiftId, decimal totalSales, int transactionCount);
}