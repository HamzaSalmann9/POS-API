namespace POS.Api.Models;

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ItemType { get; set; } = string.Empty; // RawIngredient, Product
    public string Unit { get; set; } = string.Empty;     // kg, g, litre, pcs
    public string? Category { get; set; }
    public decimal? Price { get; set; }
    public decimal? CurrentQuantity { get; set; }
    public decimal? LowStockThreshold { get; set; } // absolute quantity, same unit as the item
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
