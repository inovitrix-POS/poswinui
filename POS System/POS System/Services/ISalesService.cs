using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Data.Entities;

namespace POS_System.Services;

public interface ISalesService
{
    Task<Sale> CreateSaleAsync(Sale sale);
    Task<Sale?> GetSaleByIdAsync(int id);
    Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Sale>> GetTodaysSalesAsync();
    Task<decimal> GetTodaysTotalAsync();
    Task<string> GenerateSaleNumberAsync();
}