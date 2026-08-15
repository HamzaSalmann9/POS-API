namespace POS.Api.Models;

public class ReconciliationRow
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public DateTime CountDate { get; set; }
    public decimal? PreviousQuantity { get; set; }
    public decimal CountedQuantity { get; set; }
    public decimal UsedQuantity { get; set; } // stock out: Previous - Counted (positive = consumed)
    public bool IsLowStock { get; set; }
}

public class ItemsSoldRow
{
    public string Name { get; set; } = string.Empty;
    public string LineType { get; set; } = string.Empty; // Item or Deal
    public decimal TotalQuantity { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class RevenueCostRow
{
    public DateTime Day { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
}

public class RawMaterialUsageRow
{
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal TotalUsed { get; set; }
}

public class DailyCategorySalesRow
{
    public DateTime SaleDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class DailySummaryRow
{
    public DateTime SaleDate { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalTax { get; set; }
    public decimal GrandTotal { get; set; }
}

public class ItemsSoldBreakdownRow
{
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal StandaloneQty { get; set; }
    public decimal StandaloneRevenue { get; set; }
    public decimal DealComponentQty { get; set; }
    public decimal CombinedQty { get; set; }
}

public class DailyInventoryLedgerRow
{
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public DateTime LedgerDate { get; set; }
    public decimal Bought { get; set; }
    public decimal Used { get; set; }
    public decimal? Remaining { get; set; }
}

public class PurchasesSummaryRow
{
    public string ItemName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal TotalQuantity { get; set; }
    public decimal TotalCost { get; set; }
}
