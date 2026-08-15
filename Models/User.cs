namespace POS.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Admin, Cashier, StockManager
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
