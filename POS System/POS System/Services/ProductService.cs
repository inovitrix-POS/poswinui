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

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IUnitOfWork unitOfWork, ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return products.Where(p => p.IsActive);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all products");
            throw;
        }
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Products.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get product by ID {ProductId}", id);
            throw;
        }
    }

    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return products.FirstOrDefault(p => p.Barcode == barcode && p.IsActive);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get product by barcode {Barcode}", barcode);
            throw;
        }
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return products.Where(p => p.IsActive && 
                (p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                 p.SKU?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                 p.Barcode?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search products with term {SearchTerm}", searchTerm);
            throw;
        }
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return products.Where(p => p.CategoryId == categoryId && p.IsActive);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get products by category {CategoryId}", categoryId);
            throw;
        }
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        try
        {
            product.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Product created: {ProductName} (ID: {ProductId})", product.Name, product.Id);
            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create product {ProductName}", product.Name);
            throw;
        }
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        try
        {
            product.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Product updated: {ProductName} (ID: {ProductId})", product.Name, product.Id);
            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update product {ProductId}", product.Id);
            throw;
        }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Product soft deleted: {ProductName} (ID: {ProductId})", product.Name, id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete product {ProductId}", id);
            throw;
        }
    }

    public async Task<bool> UpdateStockAsync(int productId, int quantity)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null) return false;

            product.StockQuantity = quantity;
            product.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Stock updated for product {ProductId}: {Quantity}", productId, quantity);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update stock for product {ProductId}", productId);
            throw;
        }
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return products.Where(p => p.IsActive && p.TrackInventory && 
                p.ReorderPoint.HasValue && p.StockQuantity <= p.ReorderPoint.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get low stock products");
            throw;
        }
    }
}