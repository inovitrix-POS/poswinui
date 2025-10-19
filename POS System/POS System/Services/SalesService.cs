using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

public class SalesService : ISalesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SalesService> _logger;

    public SalesService(IUnitOfWork unitOfWork, ILogger<SalesService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Sale> CreateSaleAsync(Sale sale)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            sale.SaleNumber = await GenerateSaleNumberAsync();
            sale.CreatedAt = DateTime.UtcNow;

            // Update inventory for each item
            foreach (var item in sale.SaleItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product != null && product.TrackInventory)
                {
                    product.StockQuantity -= item.Quantity;
                    await _unitOfWork.Products.UpdateAsync(product);
                }
            }

            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Sale created: {SaleNumber} - Total: {Total}", sale.SaleNumber, sale.TotalAmount);
            return sale;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Failed to create sale");
            throw;
        }
    }

    public async Task<Sale?> GetSaleByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Sales.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get sale by ID {SaleId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            return sales.Where(s => s.CreatedAt.Date >= startDate.Date && s.CreatedAt.Date <= endDate.Date);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get sales by date range");
            throw;
        }
    }

    public async Task<IEnumerable<Sale>> GetTodaysSalesAsync()
    {
        return await GetSalesByDateRangeAsync(DateTime.Today, DateTime.Today);
    }

    public async Task<decimal> GetTodaysTotalAsync()
    {
        var todaysSales = await GetTodaysSalesAsync();
        return todaysSales.Sum(s => s.TotalAmount);
    }

    public async Task<string> GenerateSaleNumberAsync()
    {
        var today = DateTime.Today;
        var sales = await GetTodaysSalesAsync();
        var count = sales.Count() + 1;
        return $"S{today:yyyyMMdd}{count:D4}";
    }
}