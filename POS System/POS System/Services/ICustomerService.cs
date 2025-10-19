using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Data.Entities;

namespace POS_System.Services;

/// <summary>
/// Interface for customer management operations
/// </summary>
public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<Customer?> GetCustomerByPhoneAsync(string phone);
    Task<Customer?> GetCustomerByEmailAsync(string email);
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(Customer customer);
    Task<bool> DeleteCustomerAsync(int id);
    Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm);
    Task AddLoyaltyPointsAsync(int customerId, decimal points);
    Task<bool> RedeemLoyaltyPointsAsync(int customerId, decimal points);
    Task UpdateCustomerStatsAsync(int customerId, decimal saleAmount);
}