namespace POS_System.Models;

public class StockLevelData
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int ReorderLevel { get; set; }
    public decimal Value { get; set; }
}

public class InventoryTurnoverData
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal AverageStock { get; set; }
    public decimal TurnoverRate { get; set; }
}

public class StockMovementData
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int OpeningStock { get; set; }
    public int PurchasedQuantity { get; set; }
    public int SoldQuantity { get; set; }
    public int ClosingStock { get; set; }
}