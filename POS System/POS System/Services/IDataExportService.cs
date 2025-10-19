using System;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

/// <summary>
/// Interface for data export operations
/// </summary>
public interface IDataExportService
{
    // Sales Data Export
    Task<ExportResult> ExportSalesDataAsync(DateTime? startDate, DateTime? endDate, ExportFormat format, string outputPath);
    Task<ExportResult> ExportSalesReportAsync(string outputPath, ExportFormat format = ExportFormat.Excel);
    
    // Product Data Export
    Task<ExportResult> ExportProductsAsync(string outputPath, ExportFormat format = ExportFormat.CSV);
    Task<ExportResult> ExportInventoryDataAsync(string outputPath, ExportFormat format = ExportFormat.Excel);
    
    // Customer Data Export
    Task<ExportResult> ExportCustomersAsync(string outputPath, ExportFormat format = ExportFormat.CSV);
    Task<ExportResult> ExportCustomerAnalyticsAsync(string outputPath, ExportFormat format = ExportFormat.Excel);
    
    // Financial Data Export
    Task<ExportResult> ExportFinancialDataAsync(DateTime? startDate, DateTime? endDate, ExportFormat format, string outputPath);
    Task<ExportResult> ExportTaxReportAsync(DateTime? startDate, DateTime? endDate, string outputPath);
    
    // Bulk Export Operations
    Task<ExportResult> ExportAllDataAsync(string outputDirectory, ExportFormat format = ExportFormat.Excel);
    Task<ExportResult> ExportBackupDataAsync(string outputPath);
}