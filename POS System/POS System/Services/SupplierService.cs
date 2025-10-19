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

public class SupplierService : ISupplierService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SupplierService> _logger;

    public SupplierService(IUnitOfWork unitOfWork, ILogger<SupplierService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<Supplier>> GetAllSuppliersAsync()
    {
        try
        {
            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
            return suppliers.Where(s => s.IsActive).OrderBy(s => s.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all suppliers");
            throw;
        }
    }

    public async Task<Supplier?> GetSupplierByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Suppliers.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier with ID {SupplierId}", id);
            throw;
        }
    }

    public async Task<Supplier> CreateSupplierAsync(Supplier supplier)
    {
        try
        {
            supplier.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Suppliers.AddAsync(supplier);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Supplier created: {SupplierName}", supplier.Name);
            return supplier;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating supplier: {SupplierName}", supplier.Name);
            throw;
        }
    }

    public async Task<Supplier> UpdateSupplierAsync(Supplier supplier)
    {
        try
        {
            supplier.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Suppliers.UpdateAsync(supplier);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Supplier updated: {SupplierName}", supplier.Name);
            return supplier;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating supplier: {SupplierName}", supplier.Name);
            throw;
        }
    }

    public async Task<bool> DeleteSupplierAsync(int id)
    {
        try
        {
            var supplier = await GetSupplierByIdAsync(id);
            if (supplier == null) return false;

            supplier.IsActive = false;
            supplier.UpdatedAt = DateTime.UtcNow;
            await UpdateSupplierAsync(supplier);
            
            _logger.LogInformation("Supplier deactivated: {SupplierName}", supplier.Name);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting supplier with ID {SupplierId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Supplier>> SearchSuppliersAsync(string searchTerm)
    {
        try
        {
            var suppliers = await GetAllSuppliersAsync();
            return suppliers.Where(s => 
                s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                (s.ContactPerson?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (s.Email?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching suppliers with term: {SearchTerm}", searchTerm);
            throw;
        }
    }
}