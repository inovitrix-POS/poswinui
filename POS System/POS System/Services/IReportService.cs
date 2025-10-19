using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

public interface IReportService
{
    Task<SalesReportData> GetDailySalesReportAsync(DateTime date);
    Task<SalesReportData> GetWeeklySalesReportAsync(DateTime startDate);
    Task<SalesReportData> GetMonthlySalesReportAsync(int year, int month);
    Task<IEnumerable<ProductPerformanceData>> GetTopProductsAsync(DateTime startDate, DateTime endDate, int count = 10);
    Task<IEnumerable<EmployeePerformanceData>> GetEmployeePerformanceAsync(DateTime startDate, DateTime endDate);
    Task<PaymentMethodAnalysisData> GetPaymentMethodAnalysisAsync(DateTime startDate, DateTime endDate);
}