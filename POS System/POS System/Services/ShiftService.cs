using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

public class ShiftService : IShiftService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ShiftService> _logger;

    public ShiftService(IUnitOfWork unitOfWork, ILogger<ShiftService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<Shift>> GetAllShiftsAsync()
    {
        try
        {
            return await _unitOfWork.Shifts.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all shifts");
            throw;
        }
    }

    public async Task<Shift?> GetShiftByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Shifts.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving shift with ID {ShiftId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Shift>> GetShiftsByEmployeeAsync(int employeeId)
    {
        try
        {
            var shifts = await _unitOfWork.Shifts.GetAllAsync();
            return shifts.Where(s => s.EmployeeId == employeeId).OrderByDescending(s => s.ShiftDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving shifts for employee {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task<IEnumerable<Shift>> GetShiftsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var shifts = await _unitOfWork.Shifts.GetAllAsync();
            return shifts.Where(s => s.ShiftDate >= startDate && s.ShiftDate <= endDate)
                        .OrderByDescending(s => s.ShiftDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving shifts for date range {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<Shift> CreateShiftAsync(Shift shift)
    {
        try
        {
            shift.CreatedAt = DateTime.UtcNow;
            shift.UpdatedAt = DateTime.UtcNow;
            
            await _unitOfWork.Shifts.AddAsync(shift);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Shift created with ID {ShiftId} for employee {EmployeeId}", shift.Id, shift.EmployeeId);
            return shift;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating shift for employee {EmployeeId}", shift.EmployeeId);
            throw;
        }
    }

    public async Task<Shift> UpdateShiftAsync(Shift shift)
    {
        try
        {
            shift.UpdatedAt = DateTime.UtcNow;
            
            await _unitOfWork.Shifts.UpdateAsync(shift);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Shift updated with ID {ShiftId}", shift.Id);
            return shift;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating shift with ID {ShiftId}", shift.Id);
            throw;
        }
    }

    public async Task<bool> DeleteShiftAsync(int id)
    {
        try
        {
            var shift = await _unitOfWork.Shifts.GetByIdAsync(id);
            if (shift != null)
            {
                await _unitOfWork.Shifts.DeleteAsync(shift);
                await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return false;
            }
            
            _logger.LogInformation("Shift deleted with ID {ShiftId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting shift with ID {ShiftId}", id);
            return false;
        }
    }

    public async Task<Shift?> StartShiftAsync(int employeeId)
    {
        try
        {
            var activeShift = await GetActiveShiftByEmployeeAsync(employeeId);
            if (activeShift != null)
            {
                _logger.LogWarning("Employee {EmployeeId} already has an active shift", employeeId);
                return activeShift;
            }

            var shift = new Shift
            {
                EmployeeId = employeeId,
                ShiftDate = DateTime.Today,
                StartTime = DateTime.Now,
                PlannedHours = 8,
                Status = "InProgress"
            };

            return await CreateShiftAsync(shift);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting shift for employee {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task<Shift?> EndShiftAsync(int shiftId)
    {
        try
        {
            var shift = await GetShiftByIdAsync(shiftId);
            if (shift == null || shift.Status != "InProgress")
            {
                _logger.LogWarning("Cannot end shift {ShiftId} - not found or not in progress", shiftId);
                return null;
            }

            shift.EndTime = DateTime.Now;
            shift.ActualHours = (decimal)(shift.EndTime.Value - shift.StartTime).TotalHours;
            shift.Status = "Completed";

            return await UpdateShiftAsync(shift);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error ending shift with ID {ShiftId}", shiftId);
            throw;
        }
    }

    public async Task<Shift?> GetActiveShiftByEmployeeAsync(int employeeId)
    {
        try
        {
            var shifts = await _unitOfWork.Shifts.GetAllAsync();
            return shifts.FirstOrDefault(s => s.EmployeeId == employeeId && s.Status == "InProgress");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active shift for employee {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task UpdateShiftPerformanceAsync(int shiftId, decimal totalSales, int transactionCount)
    {
        try
        {
            var shift = await GetShiftByIdAsync(shiftId);
            if (shift != null)
            {
                shift.TotalSales = totalSales;
                shift.TransactionCount = transactionCount;
                await UpdateShiftAsync(shift);
                
                _logger.LogInformation("Updated performance for shift {ShiftId}: Sales={TotalSales}, Transactions={TransactionCount}", 
                    shiftId, totalSales, transactionCount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating performance for shift {ShiftId}", shiftId);
            throw;
        }
    }
}