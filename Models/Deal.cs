namespace POS.Api.Models;

public class Deal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<DealItem> Items { get; set; } = new();
}

public class DealItem
{
    public int Id { get; set; }
    public int DealId { get; set; }
    public int ItemId { get; set; }
    public decimal Quantity { get; set; }
    public string? ItemName { get; set; }
    public string? Unit { get; set; }
}
