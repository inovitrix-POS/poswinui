using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Models;

namespace POS_System.Services;

public interface IInventoryReportService
{
    Task<IEnumerable<StockLevelData>> GetCurrentStockLevelsAsync();
    Task<IEnumerable<StockLevelData>> GetLowStockItemsAsync(int threshold = 10);
    Task<IEnumerable<InventoryTurnoverData>> GetInventoryTurnoverAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<StockMovementData>> GetStockMovementReportAsync(DateTime startDate, DateTime endDate);
}