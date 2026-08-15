namespace POS.Api.DTOs;

public record DealItemRequest(int ItemId, decimal Quantity);
public record CreateDealRequest(string Name, decimal Price, List<DealItemRequest> Items);
public record UpdateDealRequest(string Name, decimal Price, bool IsActive);
