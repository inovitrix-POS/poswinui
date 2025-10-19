using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IUnitOfWork unitOfWork, ILogger<EmployeeService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        try
        {
            return await _unitOfWork.Employees.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all employees");
            throw;
        }
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Employees.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving employee with ID {EmployeeId}", id);
            throw;
        }
    }

    public async Task<Employee?> GetEmployeeByUserIdAsync(int userId)
    {
        try
        {
            var employees = await _unitOfWork.Employees.GetAllAsync();
            return employees.FirstOrDefault(e => e.UserId == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving employee with User ID {UserId}", userId);
            throw;
        }
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee)
    {
        try
        {
            employee.CreatedAt = DateTime.UtcNow;
            employee.UpdatedAt = DateTime.UtcNow;
            
            await _unitOfWork.Employees.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Employee created with ID {EmployeeId}", employee.Id);
            return employee;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating employee");
            throw;
        }
    }

    public async Task<Employee> UpdateEmployeeAsync(Employee employee)
    {
        try
        {
            employee.UpdatedAt = DateTime.UtcNow;
            
            await _unitOfWork.Employees.UpdateAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Employee updated with ID {EmployeeId}", employee.Id);
            return employee;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating employee with ID {EmployeeId}", employee.Id);
            throw;
        }
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        try
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);
            if (employee != null)
            {
                await _unitOfWork.Employees.DeleteAsync(employee);
                await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return false;
            }
            
            _logger.LogInformation("Employee deleted with ID {EmployeeId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting employee with ID {EmployeeId}", id);
            return false;
        }
    }

    public async Task<bool> DeactivateEmployeeAsync(int id)
    {
        try
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);
            if (employee != null)
            {
                employee.IsActive = false;
                employee.TerminationDate = DateTime.UtcNow;
                employee.UpdatedAt = DateTime.UtcNow;
                
                await _unitOfWork.Employees.UpdateAsync(employee);
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogInformation("Employee deactivated with ID {EmployeeId}", id);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating employee with ID {EmployeeId}", id);
            return false;
        }
    }

    public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm)
    {
        try
        {
            var employees = await _unitOfWork.Employees.GetAllAsync();
            return employees.Where(e => 
                e.EmployeeCode.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                e.User.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                e.User.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                e.Department.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                e.Position.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching employees with term {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task<decimal> CalculateCommissionAsync(int employeeId, DateTime startDate, DateTime endDate)
    {
        try
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(employeeId);
            if (employee == null) return 0;

            var sales = await _unitOfWork.Sales.GetAllAsync();
            var employeeSales = sales.Where(s => 
                s.EmployeeId == employeeId && 
                s.SaleDate >= startDate && 
                s.SaleDate <= endDate);

            var totalSales = employeeSales.Sum(s => s.TotalAmount);
            var commission = totalSales * (employee.CommissionRate / 100);

            _logger.LogInformation("Commission calculated for Employee {EmployeeId}: {Commission}", employeeId, commission);
            return commission;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating commission for employee {EmployeeId}", employeeId);
            throw;
        }
    }

    public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync()
    {
        try
        {
            var employees = await _unitOfWork.Employees.GetAllAsync();
            return employees.Where(e => e.IsActive);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving active employees");
            throw;
        }
    }
}