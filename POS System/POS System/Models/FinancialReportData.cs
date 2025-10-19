using System;

namespace POS_System.Models;

public class ProfitLossData
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal CostOfGoodsSold { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit { get; set; }
    public decimal GrossProfitMargin { get; set; }
    public decimal NetProfitMargin { get; set; }
}

public class CashFlowData
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal CashIn { get; set; }
    public decimal CashOut { get; set; }
    public decimal NetCashFlow { get; set; }
    public decimal ClosingBalance { get; set; }
}

public class TaxReportData
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal TotalTaxCollected { get; set; }
    public decimal TaxRate { get; set; }
    public int TaxableTransactions { get; set; }
}

public class DailyCashReportData
{
    public DateTime Date { get; set; }
    public decimal OpeningCash { get; set; }
    public decimal CashSales { get; set; }
    public decimal CashExpenses { get; set; }
    public decimal ExpectedCash { get; set; }
    public decimal ActualCash { get; set; }
    public decimal Variance { get; set; }
}