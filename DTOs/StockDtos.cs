namespace POS.Api.DTOs;

public record CreateStockCountRequest(int ItemId, decimal CountedQuantity);
public record CreateStockPurchaseRequest(int ItemId, decimal QuantityReceived, decimal TotalCost, string? Notes);
