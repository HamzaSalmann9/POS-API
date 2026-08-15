namespace POS.Api.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int CashierId { get; set; }
    public string? CashierName { get; set; }
    public string? TableNumber { get; set; }
    public string Status { get; set; } = "Open"; // Open, Completed, Cancelled
    public decimal Subtotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public decimal? AmountReceived { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Only populated by sp_Order_GetOpen, for the active-orders board
    public decimal RunningTotal { get; set; }
    public int LineCount { get; set; }

    public List<OrderLine> Lines { get; set; } = new();
}

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? ItemId { get; set; }
    public int? DealId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public string? LineName { get; set; }
    public int? KotNumber { get; set; } // which kitchen-ticket batch this line was sent on
}
