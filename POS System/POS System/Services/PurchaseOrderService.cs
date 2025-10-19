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

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductService _productService;
    private readonly ILogger<PurchaseOrderService> _logger;

    public PurchaseOrderService(IUnitOfWork unitOfWork, IProductService productService, ILogger<PurchaseOrderService> logger)
    {
        _unitOfWork = unitOfWork;
        _productService = productService;
        _logger = logger;
    }

    public async Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrdersAsync()
    {
        try
        {
            var purchaseOrders = await _unitOfWork.PurchaseOrders.GetAllAsync();
            return purchaseOrders.OrderByDescending(po => po.OrderDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all purchase orders");
            throw;
        }
    }

    public async Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.PurchaseOrders.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving purchase order with ID {PurchaseOrderId}", id);
            throw;
        }
    }

    public async Task<PurchaseOrder> CreatePurchaseOrderAsync(PurchaseOrder purchaseOrder)
    {
        try
        {
            purchaseOrder.OrderNumber = await GenerateOrderNumberAsync();
            purchaseOrder.CreatedAt = DateTime.UtcNow;
            
            // Calculate total amount
            purchaseOrder.TotalAmount = purchaseOrder.PurchaseOrderItems.Sum(item => item.TotalPrice);
            
            await _unitOfWork.PurchaseOrders.AddAsync(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Purchase order created: {OrderNumber}", purchaseOrder.OrderNumber);
            return purchaseOrder;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating purchase order");
            throw;
        }
    }

    public async Task<PurchaseOrder> UpdatePurchaseOrderAsync(PurchaseOrder purchaseOrder)
    {
        try
        {
            purchaseOrder.UpdatedAt = DateTime.UtcNow;
            purchaseOrder.TotalAmount = purchaseOrder.PurchaseOrderItems.Sum(item => item.TotalPrice);
            
            await _unitOfWork.PurchaseOrders.UpdateAsync(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Purchase order updated: {OrderNumber}", purchaseOrder.OrderNumber);
            return purchaseOrder;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating purchase order: {OrderNumber}", purchaseOrder.OrderNumber);
            throw;
        }
    }

    public async Task<bool> DeletePurchaseOrderAsync(int id)
    {
        try
        {
            var purchaseOrder = await GetPurchaseOrderByIdAsync(id);
            if (purchaseOrder == null) return false;

            if (purchaseOrder.Status == "Received")
            {
                _logger.LogWarning("Cannot delete received purchase order: {OrderNumber}", purchaseOrder.OrderNumber);
                return false;
            }

            await _unitOfWork.PurchaseOrders.DeleteAsync(purchaseOrder);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Purchase order deleted: {OrderNumber}", purchaseOrder.OrderNumber);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting purchase order with ID {PurchaseOrderId}", id);
            throw;
        }
    }

    public async Task<string> GenerateOrderNumberAsync()
    {
        try
        {
            var today = DateTime.Today;
            var prefix = $"PO{today:yyyyMMdd}";
            
            var todayOrders = await _unitOfWork.PurchaseOrders.GetAllAsync();
            var todayCount = todayOrders.Count(po => po.OrderNumber.StartsWith(prefix));
            
            return $"{prefix}{(todayCount + 1):D3}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating order number");
            throw;
        }
    }

    public async Task<PurchaseOrder> ReceiveGoodsAsync(int purchaseOrderId, Dictionary<int, int> receivedQuantities)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();
            
            var purchaseOrder = await GetPurchaseOrderByIdAsync(purchaseOrderId);
            if (purchaseOrder == null)
                throw new ArgumentException("Purchase order not found");

            foreach (var item in purchaseOrder.PurchaseOrderItems)
            {
                if (receivedQuantities.TryGetValue(item.Id, out int receivedQty))
                {
                    item.ReceivedQuantity = receivedQty;
                    
                    // Update product stock
                    var product = await _productService.GetProductByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += receivedQty;
                        await _productService.UpdateProductAsync(product);
                    }
                }
            }

            purchaseOrder.Status = "Received";
            purchaseOrder.ActualDeliveryDate = DateTime.UtcNow;
            await UpdatePurchaseOrderAsync(purchaseOrder);
            
            await _unitOfWork.CommitTransactionAsync();
            
            _logger.LogInformation("Goods received for purchase order: {OrderNumber}", purchaseOrder.OrderNumber);
            return purchaseOrder;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error receiving goods for purchase order ID {PurchaseOrderId}", purchaseOrderId);
            throw;
        }
    }

    public async Task<IEnumerable<PurchaseOrder>> GetPurchaseOrdersBySupplierAsync(int supplierId)
    {
        try
        {
            var purchaseOrders = await GetAllPurchaseOrdersAsync();
            return purchaseOrders.Where(po => po.SupplierId == supplierId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving purchase orders for supplier ID {SupplierId}", supplierId);
            throw;
        }
    }
}