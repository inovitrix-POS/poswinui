using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Repositories;
using POS_System.Models;

namespace POS_System.Services;

public class InventoryReportService : IInventoryReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<InventoryReportService> _logger;

    public InventoryReportService(IUnitOfWork unitOfWork, ILogger<InventoryReportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<StockLevelData>> GetCurrentStockLevelsAsync()
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            
            return products.Where(p => p.IsActive).Select(p => new StockLevelData
            {
                ProductId = p.Id,
                ProductName = p.Name,
                SKU = p.SKU ?? string.Empty,
                CurrentStock = p.StockQuantity,
                ReorderLevel = p.ReorderPoint ?? 0,
                Value = p.StockQuantity * p.Price
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current stock levels");
            throw;
        }
    }

    public async Task<IEnumerable<StockLevelData>> GetLowStockItemsAsync(int threshold = 10)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            
            return products
                .Where(p => p.IsActive && p.StockQuantity <= threshold)
                .Select(p => new StockLevelData
                {
                    ProductId = p.Id,
                    ProductName = p.Name,
                    SKU = p.SKU ?? string.Empty,
                    CurrentStock = p.StockQuantity,
                    ReorderLevel = p.ReorderPoint ?? 0,
                    Value = p.StockQuantity * p.Price
                })
                .OrderBy(s => s.CurrentStock);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting low stock items with threshold {Threshold}", threshold);
            throw;
        }
    }

    public async Task<IEnumerable<InventoryTurnoverData>> GetInventoryTurnoverAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var saleItems = await _unitOfWork.SaleItems.GetAllAsync();

            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);
            var filteredSaleIds = filteredSales.Select(s => s.Id).ToHashSet();

            return products.Where(p => p.IsActive).Select(p => new InventoryTurnoverData
            {
                ProductId = p.Id,
                ProductName = p.Name,
                QuantitySold = saleItems.Where(si => filteredSaleIds.Contains(si.SaleId) && si.ProductId == p.Id).Sum(si => si.Quantity),
                AverageStock = p.StockQuantity,
                TurnoverRate = p.StockQuantity > 0 ? 
                    (decimal)saleItems.Where(si => filteredSaleIds.Contains(si.SaleId) && si.ProductId == p.Id).Sum(si => si.Quantity) / p.StockQuantity : 0
            }).OrderByDescending(t => t.TurnoverRate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting inventory turnover for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<IEnumerable<StockMovementData>> GetStockMovementReportAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var saleItems = await _unitOfWork.SaleItems.GetAllAsync();
            var purchaseOrders = await _unitOfWork.PurchaseOrders.GetAllAsync();
            var purchaseOrderItems = await _unitOfWork.PurchaseOrderItems.GetAllAsync();

            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);
            var filteredSaleIds = filteredSales.Select(s => s.Id).ToHashSet();
            
            var filteredPurchaseOrders = purchaseOrders.Where(po => po.OrderDate >= startDate && po.OrderDate < endDate);
            var filteredPurchaseOrderIds = filteredPurchaseOrders.Select(po => po.Id).ToHashSet();

            return products.Where(p => p.IsActive).Select(p => new StockMovementData
            {
                ProductId = p.Id,
                ProductName = p.Name,
                OpeningStock = p.StockQuantity,
                PurchasedQuantity = purchaseOrderItems.Where(poi => filteredPurchaseOrderIds.Contains(poi.PurchaseOrderId) && poi.ProductId == p.Id).Sum(poi => poi.Quantity),
                SoldQuantity = saleItems.Where(si => filteredSaleIds.Contains(si.SaleId) && si.ProductId == p.Id).Sum(si => si.Quantity),
                ClosingStock = p.StockQuantity
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stock movement report for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }
}