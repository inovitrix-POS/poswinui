using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Repositories;
using POS_System.Models;

namespace POS_System.Services;

public class FinancialReportService : IFinancialReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FinancialReportService> _logger;

    public FinancialReportService(IUnitOfWork unitOfWork, ILogger<FinancialReportService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ProfitLossData> GetProfitLossReportAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var saleItems = await _unitOfWork.SaleItems.GetAllAsync();
            var products = await _unitOfWork.Products.GetAllAsync();

            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);
            var filteredSaleIds = filteredSales.Select(s => s.Id).ToHashSet();
            var filteredSaleItems = saleItems.Where(si => filteredSaleIds.Contains(si.SaleId));

            var totalRevenue = filteredSales.Sum(s => s.TotalAmount);
            var costOfGoodsSold = filteredSaleItems.Sum(si => 
                (products.FirstOrDefault(p => p.Id == si.ProductId)?.CostPrice ?? 0) * si.Quantity);
            var grossProfit = totalRevenue - costOfGoodsSold;
            var totalExpenses = 0m; // Would come from expense tracking system
            var netProfit = grossProfit - totalExpenses;

            return new ProfitLossData
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalRevenue = totalRevenue,
                CostOfGoodsSold = costOfGoodsSold,
                GrossProfit = grossProfit,
                TotalExpenses = totalExpenses,
                NetProfit = netProfit,
                GrossProfitMargin = totalRevenue > 0 ? (grossProfit / totalRevenue) * 100 : 0,
                NetProfitMargin = totalRevenue > 0 ? (netProfit / totalRevenue) * 100 : 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating P&L report for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<CashFlowData> GetCashFlowReportAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);

            var cashSales = filteredSales.Where(s => s.PaymentMethod == "Cash").Sum(s => s.TotalAmount);
            var openingBalance = 0m; // Would come from cash management system
            var cashExpenses = 0m; // Would come from expense tracking system
            var netCashFlow = cashSales - cashExpenses;
            var closingBalance = openingBalance + netCashFlow;

            return new CashFlowData
            {
                StartDate = startDate,
                EndDate = endDate,
                OpeningBalance = openingBalance,
                CashIn = cashSales,
                CashOut = cashExpenses,
                NetCashFlow = netCashFlow,
                ClosingBalance = closingBalance
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating cash flow report for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<TaxReportData> GetTaxReportAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var filteredSales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);

            var totalTaxCollected = filteredSales.Sum(s => s.TaxAmount);
            var taxableAmount = filteredSales.Sum(s => s.SubTotal);
            var taxableTransactions = filteredSales.Count();
            var taxRate = taxableAmount > 0 ? (totalTaxCollected / taxableAmount) * 100 : 0;

            return new TaxReportData
            {
                StartDate = startDate,
                EndDate = endDate,
                TaxableAmount = taxableAmount,
                TotalTaxCollected = totalTaxCollected,
                TaxRate = taxRate,
                TaxableTransactions = taxableTransactions
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating tax report for {StartDate} to {EndDate}", startDate, endDate);
            throw;
        }
    }

    public async Task<DailyCashReportData> GetDailyCashReportAsync(DateTime date)
    {
        try
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);
            
            var sales = await _unitOfWork.Sales.GetAllAsync();
            var dailySales = sales.Where(s => s.SaleDate >= startDate && s.SaleDate < endDate);

            var cashSales = dailySales.Where(s => s.PaymentMethod == "Cash").Sum(s => s.TotalAmount);
            var openingCash = 0m; // Would come from cash management system
            var cashExpenses = 0m; // Would come from expense tracking system
            var expectedCash = openingCash + cashSales - cashExpenses;
            var actualCash = expectedCash; // Would come from actual cash count
            var variance = actualCash - expectedCash;

            return new DailyCashReportData
            {
                Date = date,
                OpeningCash = openingCash,
                CashSales = cashSales,
                CashExpenses = cashExpenses,
                ExpectedCash = expectedCash,
                ActualCash = actualCash,
                Variance = variance
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating daily cash report for {Date}", date);
            throw;
        }
    }
}