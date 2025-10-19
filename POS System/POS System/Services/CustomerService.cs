using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using POS_System.Data;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

/// <summary>
/// Service for customer management operations
/// </summary>
public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(IUnitOfWork unitOfWork, ILogger<CustomerService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        try
        {
            return await _unitOfWork.Customers.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all customers");
            throw;
        }
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Customers.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get customer by ID {CustomerId}", id);
            throw;
        }
    }

    public async Task<Customer?> GetCustomerByPhoneAsync(string phone)
    {
        try
        {
            var customers = await _unitOfWork.Customers.FindAsync(c => c.Phone == phone);
            return customers.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get customer by phone {Phone}", phone);
            throw;
        }
    }

    public async Task<Customer?> GetCustomerByEmailAsync(string email)
    {
        try
        {
            var customers = await _unitOfWork.Customers.FindAsync(c => c.Email == email);
            return customers.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get customer by email {Email}", email);
            throw;
        }
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        try
        {
            customer.CreatedAt = DateTime.Now;
            customer.UpdatedAt = DateTime.Now;
            
            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Customer created successfully: {CustomerName}", customer.Name);
            return customer;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create customer {CustomerName}", customer.Name);
            throw;
        }
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        try
        {
            customer.UpdatedAt = DateTime.Now;
            
            await _unitOfWork.Customers.UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Customer updated successfully: {CustomerName}", customer.Name);
            return customer;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update customer {CustomerId}", customer.Id);
            throw;
        }
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
                return false;

            customer.IsActive = false;
            customer.UpdatedAt = DateTime.Now;
            
            await _unitOfWork.Customers.UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Customer deactivated successfully: {CustomerId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete customer {CustomerId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Customer>> SearchCustomersAsync(string searchTerm)
    {
        try
        {
            return await _unitOfWork.Customers.FindAsync(c => 
                c.Name.Contains(searchTerm) || 
                (c.Phone != null && c.Phone.Contains(searchTerm)) ||
                (c.Email != null && c.Email.Contains(searchTerm)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search customers with term {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task AddLoyaltyPointsAsync(int customerId, decimal points)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (customer != null)
            {
                customer.LoyaltyPoints += points;
                customer.UpdatedAt = DateTime.Now;
                
                await _unitOfWork.Customers.UpdateAsync(customer);
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogInformation("Added {Points} loyalty points to customer {CustomerId}", points, customerId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add loyalty points to customer {CustomerId}", customerId);
            throw;
        }
    }

    public async Task<bool> RedeemLoyaltyPointsAsync(int customerId, decimal points)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (customer == null || customer.LoyaltyPoints < points)
                return false;

            customer.LoyaltyPoints -= points;
            customer.UpdatedAt = DateTime.Now;
            
            await _unitOfWork.Customers.UpdateAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Redeemed {Points} loyalty points from customer {CustomerId}", points, customerId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to redeem loyalty points from customer {CustomerId}", customerId);
            throw;
        }
    }

    public async Task UpdateCustomerStatsAsync(int customerId, decimal saleAmount)
    {
        try
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (customer != null)
            {
                customer.TotalSpent += saleAmount;
                customer.TotalVisits += 1;
                customer.LastVisit = DateTime.Now;
                customer.UpdatedAt = DateTime.Now;
                
                // Award loyalty points (1 point per dollar spent)
                customer.LoyaltyPoints += Math.Floor(saleAmount);
                
                await _unitOfWork.Customers.UpdateAsync(customer);
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogInformation("Updated customer stats for {CustomerId}: ${SaleAmount}", customerId, saleAmount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update customer stats for {CustomerId}", customerId);
            throw;
        }
    }
}