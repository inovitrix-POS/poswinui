using System;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

public interface IFinancialReportService
{
    Task<ProfitLossData> GetProfitLossReportAsync(DateTime startDate, DateTime endDate);
    Task<CashFlowData> GetCashFlowReportAsync(DateTime startDate, DateTime endDate);
    Task<TaxReportData> GetTaxReportAsync(DateTime startDate, DateTime endDate);
    Task<DailyCashReportData> GetDailyCashReportAsync(DateTime date);
}