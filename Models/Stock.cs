namespace POS.Api.Models;

public class StockCount
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string? ItemName { get; set; }
    public string? Unit { get; set; }
    public decimal? PreviousQuantity { get; set; }
    public decimal CountedQuantity { get; set; }
    public decimal? ThresholdValue { get; set; }
    public bool IsLowStock { get; set; }
    public int CountedByUserId { get; set; }
    public string? CountedByUsername { get; set; }
    public DateTime CountedAt { get; set; }
}

public class StockPurchase
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string? ItemName { get; set; }
    public string? Unit { get; set; }
    public decimal QuantityReceived { get; set; }
    public decimal TotalCost { get; set; }
    public decimal? UnitCost { get; set; }
    public int PurchasedByUserId { get; set; }
    public string? PurchasedByUsername { get; set; }
    public string? Notes { get; set; }
    public DateTime PurchasedAt { get; set; }
}
