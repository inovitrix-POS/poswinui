using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using POS_System.Data;
using POS_System.Data.Repositories;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Service for data export operations
/// </summary>
public class DataExportService : IDataExportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DataExportService> _logger;

    public DataExportService(IUnitOfWork unitOfWork, ILogger<DataExportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ExportResult> ExportSalesDataAsync(DateTime? startDate, DateTime? endDate, ExportFormat format, string outputPath)
    {
        try
        {
            _logger.LogInformation("Exporting sales data from {StartDate} to {EndDate}", startDate, endDate);

            var query = _unitOfWork.Sales.GetAllAsync();
            var sales = await query;

            if (startDate.HasValue)
                sales = sales.Where(s => s.SaleDate >= startDate.Value);
            
            if (endDate.HasValue)
                sales = sales.Where(s => s.SaleDate <= endDate.Value);

            var salesData = sales.Select(s => new
            {
                s.Id,
                s.SaleDate,
                s.TotalAmount,
                s.TaxAmount,
                s.DiscountAmount,
                s.PaymentMethod,
                CustomerName = s.Customer?.Name ?? "Walk-in",
                EmployeeName = s.Employee?.User?.Username ?? "Unknown",
                ItemCount = s.SaleItems?.Count ?? 0
            }).ToList();

            var fileName = $"sales_export_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(salesData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Sales data exported successfully",
                OutputPath = fullPath,
                RecordCount = salesData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export sales data");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportSalesReportAsync(string outputPath, ExportFormat format = ExportFormat.Excel)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var reportData = sales.GroupBy(s => s.SaleDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalSales = g.Sum(s => s.TotalAmount),
                    TransactionCount = g.Count(),
                    AverageTransaction = g.Average(s => s.TotalAmount),
                    TotalTax = g.Sum(s => s.TaxAmount),
                    TotalDiscount = g.Sum(s => s.DiscountAmount)
                }).OrderBy(r => r.Date).ToList();

            var fileName = $"sales_report_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(reportData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Sales report exported successfully",
                OutputPath = fullPath,
                RecordCount = reportData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export sales report");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportProductsAsync(string outputPath, ExportFormat format = ExportFormat.CSV)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var productData = products.Select(p => new
            {
                p.Id,
                p.Name,
                p.SKU,
                p.Barcode,
                p.Price,
                p.CostPrice,
                p.StockQuantity,
                MinStockLevel = p.ReorderPoint ?? 0,
                CategoryName = p.Category?.Name ?? "Uncategorized",
                p.Description,
                p.IsActive,
                p.CreatedAt,
                p.UpdatedAt
            }).ToList();

            var fileName = $"products_export_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(productData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Products exported successfully",
                OutputPath = fullPath,
                RecordCount = productData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export products");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportInventoryDataAsync(string outputPath, ExportFormat format = ExportFormat.Excel)
    {
        try
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var inventoryData = products.Select(p => new
            {
                p.SKU,
                p.Name,
                CurrentStock = p.StockQuantity,
                MinimumStock = p.ReorderPoint ?? 0,
                StockValue = p.StockQuantity * p.CostPrice,
                RetailValue = p.StockQuantity * p.Price,
                StockStatus = p.StockQuantity <= (p.ReorderPoint ?? 0) ? "Low Stock" : "In Stock",
                CategoryName = p.Category?.Name ?? "Uncategorized",
                LastUpdated = p.UpdatedAt
            }).ToList();

            var fileName = $"inventory_export_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(inventoryData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Inventory data exported successfully",
                OutputPath = fullPath,
                RecordCount = inventoryData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export inventory data");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportCustomersAsync(string outputPath, ExportFormat format = ExportFormat.CSV)
    {
        try
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var customerData = customers.Select(c => new
            {
                c.Id,
                c.Name,
                c.Email,
                c.Phone,
                c.Address,
                c.LoyaltyPoints,
                TotalPurchases = c.Sales?.Sum(s => s.TotalAmount) ?? 0,
                TransactionCount = c.Sales?.Count ?? 0,
                LastPurchase = c.Sales?.Max(s => s.SaleDate),
                c.CreatedAt
            }).ToList();

            var fileName = $"customers_export_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(customerData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Customers exported successfully",
                OutputPath = fullPath,
                RecordCount = customerData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export customers");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportCustomerAnalyticsAsync(string outputPath, ExportFormat format = ExportFormat.Excel)
    {
        try
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var analyticsData = customers.Select(c => new
            {
                CustomerName = c.Name,
                TotalSpent = c.Sales?.Sum(s => s.TotalAmount) ?? 0,
                TransactionCount = c.Sales?.Count ?? 0,
                AverageTransaction = c.Sales?.Any() == true ? c.Sales.Average(s => s.TotalAmount) : 0,
                FirstPurchase = c.Sales?.Min(s => s.SaleDate),
                LastPurchase = c.Sales?.Max(s => s.SaleDate),
                LoyaltyPoints = c.LoyaltyPoints,
                CustomerSegment = GetCustomerSegment(c.Sales?.Sum(s => s.TotalAmount) ?? 0)
            }).OrderByDescending(c => c.TotalSpent).ToList();

            var fileName = $"customer_analytics_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(analyticsData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Customer analytics exported successfully",
                OutputPath = fullPath,
                RecordCount = analyticsData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export customer analytics");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportFinancialDataAsync(DateTime? startDate, DateTime? endDate, ExportFormat format, string outputPath)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            
            if (startDate.HasValue)
                sales = sales.Where(s => s.SaleDate >= startDate.Value);
            
            if (endDate.HasValue)
                sales = sales.Where(s => s.SaleDate <= endDate.Value);

            var financialData = sales.GroupBy(s => s.SaleDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    GrossSales = g.Sum(s => s.TotalAmount + s.DiscountAmount),
                    NetSales = g.Sum(s => s.TotalAmount),
                    TotalDiscount = g.Sum(s => s.DiscountAmount),
                    TotalTax = g.Sum(s => s.TaxAmount),
                    TransactionCount = g.Count(),
                    CashSales = g.Where(s => s.PaymentMethod == "Cash").Sum(s => s.TotalAmount),
                    CardSales = g.Where(s => s.PaymentMethod == "Card").Sum(s => s.TotalAmount)
                }).OrderBy(f => f.Date).ToList();

            var fileName = $"financial_export_{DateTime.Now:yyyyMMdd_HHmmss}.{GetFileExtension(format)}";
            var fullPath = Path.Combine(outputPath, fileName);

            await WriteDataToFileAsync(financialData, fullPath, format);

            return new ExportResult
            {
                Success = true,
                Message = "Financial data exported successfully",
                OutputPath = fullPath,
                RecordCount = financialData.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export financial data");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportTaxReportAsync(DateTime? startDate, DateTime? endDate, string outputPath)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            
            if (startDate.HasValue)
                sales = sales.Where(s => s.SaleDate >= startDate.Value);
            
            if (endDate.HasValue)
                sales = sales.Where(s => s.SaleDate <= endDate.Value);

            var taxData = new
            {
                ReportPeriod = $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}",
                TotalSales = sales.Sum(s => s.TotalAmount),
                TotalTaxCollected = sales.Sum(s => s.TaxAmount),
                TaxableAmount = sales.Sum(s => s.TotalAmount - s.TaxAmount),
                TransactionCount = sales.Count(),
                DailyBreakdown = sales.GroupBy(s => s.SaleDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        Sales = g.Sum(s => s.TotalAmount),
                        Tax = g.Sum(s => s.TaxAmount)
                    }).OrderBy(d => d.Date).ToList()
            };

            var fileName = $"tax_report_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var fullPath = Path.Combine(outputPath, fileName);

            await File.WriteAllTextAsync(fullPath, JsonSerializer.Serialize(taxData, new JsonSerializerOptions { WriteIndented = true }));

            return new ExportResult
            {
                Success = true,
                Message = "Tax report exported successfully",
                OutputPath = fullPath,
                RecordCount = taxData.DailyBreakdown.Count,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export tax report");
            return new ExportResult
            {
                Success = false,
                Message = "Export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportAllDataAsync(string outputDirectory, ExportFormat format = ExportFormat.Excel)
    {
        try
        {
            var results = new List<ExportResult>();
            
            results.Add(await ExportSalesDataAsync(null, null, format, outputDirectory));
            results.Add(await ExportProductsAsync(outputDirectory, format));
            results.Add(await ExportCustomersAsync(outputDirectory, format));
            results.Add(await ExportInventoryDataAsync(outputDirectory, format));

            var successCount = results.Count(r => r.Success);
            var totalRecords = results.Sum(r => r.RecordCount);
            var totalSize = results.Sum(r => r.FileSize);

            return new ExportResult
            {
                Success = successCount == results.Count,
                Message = $"Exported {successCount}/{results.Count} data sets successfully",
                OutputPath = outputDirectory,
                RecordCount = totalRecords,
                FileSize = totalSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export all data");
            return new ExportResult
            {
                Success = false,
                Message = "Bulk export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    public async Task<ExportResult> ExportBackupDataAsync(string outputPath)
    {
        try
        {
            var backupData = new
            {
                ExportDate = DateTime.UtcNow,
                Products = await _unitOfWork.Products.GetAllAsync(),
                Categories = await _unitOfWork.Categories.GetAllAsync(),
                Customers = await _unitOfWork.Customers.GetAllAsync(),
                Sales = await _unitOfWork.Sales.GetAllAsync(),
                Users = await _unitOfWork.Users.GetAllAsync()
            };

            var fileName = $"backup_export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var fullPath = Path.Combine(outputPath, fileName);

            await File.WriteAllTextAsync(fullPath, JsonSerializer.Serialize(backupData, new JsonSerializerOptions { WriteIndented = true }));

            return new ExportResult
            {
                Success = true,
                Message = "Backup data exported successfully",
                OutputPath = fullPath,
                FileSize = new FileInfo(fullPath).Length
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export backup data");
            return new ExportResult
            {
                Success = false,
                Message = "Backup export failed",
                ErrorDetails = ex.Message
            };
        }
    }

    private async Task WriteDataToFileAsync<T>(IEnumerable<T> data, string filePath, ExportFormat format)
    {
        switch (format)
        {
            case ExportFormat.CSV:
                await WriteCsvAsync(data, filePath);
                break;
            case ExportFormat.JSON:
                await WriteJsonAsync(data, filePath);
                break;
            case ExportFormat.Excel:
            default:
                await WriteJsonAsync(data, filePath); // Simplified - would use Excel library in production
                break;
        }
    }

    private async Task WriteCsvAsync<T>(IEnumerable<T> data, string filePath)
    {
        var csv = new StringBuilder();
        var properties = typeof(T).GetProperties();
        
        // Header
        csv.AppendLine(string.Join(",", properties.Select(p => p.Name)));
        
        // Data
        foreach (var item in data)
        {
            var values = properties.Select(p => p.GetValue(item)?.ToString() ?? "").Select(v => $"\"{v}\"");
            csv.AppendLine(string.Join(",", values));
        }
        
        await File.WriteAllTextAsync(filePath, csv.ToString());
    }

    private async Task WriteJsonAsync<T>(IEnumerable<T> data, string filePath)
    {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);
    }

    private string GetFileExtension(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.CSV => "csv",
            ExportFormat.Excel => "xlsx",
            ExportFormat.JSON => "json",
            ExportFormat.PDF => "pdf",
            _ => "json"
        };
    }

    private string GetCustomerSegment(decimal totalSpent)
    {
        return totalSpent switch
        {
            >= 10000 => "VIP",
            >= 5000 => "Premium",
            >= 1000 => "Regular",
            _ => "New"
        };
    }
}