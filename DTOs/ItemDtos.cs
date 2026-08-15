namespace POS.Api.DTOs;

public record CreateItemRequest(
    string Name,
    string ItemType,
    string Unit,
    string? Category,
    decimal? Price,
    decimal? CurrentQuantity,
    decimal? LowStockThreshold
);

public record UpdateItemRequest(
    string Name,
    string Unit,
    string? Category,
    decimal? Price,
    decimal? LowStockThreshold,
    bool IsActive
);
