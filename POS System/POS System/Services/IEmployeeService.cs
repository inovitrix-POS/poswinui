using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Data.Entities;

namespace POS_System.Services;

public interface IEmployeeService
{
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();
    Task<Employee?> GetEmployeeByIdAsync(int id);
    Task<Employee?> GetEmployeeByUserIdAsync(int userId);
    Task<Employee> CreateEmployeeAsync(Employee employee);
    Task<Employee> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int id);
    Task<bool> DeactivateEmployeeAsync(int id);
    Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm);
    Task<decimal> CalculateCommissionAsync(int employeeId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<Employee>> GetActiveEmployeesAsync();
}