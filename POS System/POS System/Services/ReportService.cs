using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Repositories;
using POS_System.Models;

namespace POS_System.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReportService> _logger;

    public ReportService(IUnitOfWork unitOfWork, ILogger<ReportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<SalesReportData> GetDailySalesReportAsync(DateTime date)
    {
        try
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);
            return await GenerateSalesReportAsync(startDate, endDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating daily sales report for {Date}", date);
            throw;
        }
    }

    public async Task<SalesReportData> GetWeeklySalesReportAsync(DateTime startDate)
    {
        try
        {
            var weekStart = startDate.Date;
            var weekEnd = weekStart.AddDays(7);
            return await GenerateSalesReportAsync(weekStart, weekEnd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating weekly sales report for {StartDate}", startDate);
            throw;
        }
    }

    public async Task<SalesReportData> GetMonthlySalesReportAsync(int year, int month)
    {
        try
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);
            return await GenerateSalesReportAsync(startDate, endDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating monthly sales report for {Year}-{Month}", year, month);
            throw;
        }
    }

    public async Task<IEnumerable<ProductPerformanceData>> GetTopProductsAsync(DateTime startDate, DateTime endDate, int count = 10)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var saleItems = await _unitOfWork.SaleItems.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();

            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);
            var filteredSaleIds = filteredSales.Select(s => s.Id).ToHashSet();

            var productPerformance = saleItems
                .Where(si => filteredSaleIds.Contains(si.SaleId))
                .GroupBy(si => si.ProductId)
                .Select(g => new ProductPerformanceData
                {
                    ProductId = g.Key,
                    ProductName = products.FirstOrDefault(p => p.Id == g.Key)?.Name ?? "Unknown",
                    QuantitySold = g.Sum(si => si.Quantity),
                    Revenue = g.Sum(si => si.TotalPrice),
                    Profit = g.Sum(si => si.TotalPrice - ((products.FirstOrDefault(p => p.Id == si.ProductId)?.CostPrice ?? 0) * si.Quantity))
                })
                .OrderByDescending(p => p.Revenue)
                .Take(count);

            return productPerformance;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting top products for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<IEnumerable<EmployeePerformanceData>> GetEmployeePerformanceAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var employees = await _unitOfWork.Employees.GetAllAsync();
            var shifts = await _unitOfWork.Shifts.GetAllAsync();

            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate && s.EmployeeId.HasValue);
            var filteredShifts = shifts.Where(s => s.ShiftDate >= startDate && s.ShiftDate < endDate);

            var employeePerformance = filteredSales
                .GroupBy(s => s.EmployeeId.Value)
                .Select(g => new EmployeePerformanceData
                {
                    EmployeeId = g.Key,
                    EmployeeName = employees.FirstOrDefault(e => e.Id == g.Key)?.User?.FirstName + " " + 
                                  employees.FirstOrDefault(e => e.Id == g.Key)?.User?.LastName ?? "Unknown",
                    TotalSales = g.Sum(s => s.TotalAmount),
                    TransactionCount = g.Count(),
                    Commission = g.Sum(s => s.TotalAmount * (employees.FirstOrDefault(e => e.Id == g.Key)?.CommissionRate ?? 0m) / 100m),
                    HoursWorked = filteredShifts.Where(sh => sh.EmployeeId == g.Key).Sum(sh => sh.ActualHours ?? 0)
                })
                .OrderByDescending(e => e.TotalSales);

            return employeePerformance;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting employee performance for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<PaymentMethodAnalysisData> GetPaymentMethodAnalysisAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);

            var totalAmount = filteredSales.Sum(s => s.TotalAmount);
            var paymentAnalysis = filteredSales
                .GroupBy(s => s.PaymentMethod)
                .Select(g => new PaymentMethodAnalysisData
                {
                    PaymentMethod = g.Key,
                    TransactionCount = g.Count(),
                    TotalAmount = g.Sum(s => s.TotalAmount),
                    Percentage = totalAmount > 0 ? (g.Sum(s => s.TotalAmount) / totalAmount) * 100 : 0
                })
                .OrderByDescending(p => p.TotalAmount)
                .FirstOrDefault();

            return paymentAnalysis ?? new PaymentMethodAnalysisData();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payment method analysis for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    private async Task<SalesReportData> GenerateSalesReportAsync(DateTime startDate, DateTime endDate)
    {
        var sales = await _unitOfWork.Sales.GetAllAsync();
        var saleItems = await _unitOfWork.SaleItems.GetAllAsync();

        var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);
        var filteredSaleIds = filteredSales.Select(s => s.Id).ToHashSet();
        var filteredSaleItems = saleItems.Where(si => filteredSaleIds.Contains(si.SaleId));

        return new SalesReportData
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalSales = filteredSales.Sum(s => s.TotalAmount),
            TotalTax = filteredSales.Sum(s => s.TaxAmount),
            TotalDiscount = filteredSales.Sum(s => s.DiscountAmount),
            TransactionCount = filteredSales.Count(),
            AverageTransactionValue = filteredSales.Any() ? filteredSales.Average(s => s.TotalAmount) : 0,
            ItemsSold = filteredSaleItems.Sum(si => si.Quantity)
        };
    }
}