using POS.Api.DTOs;
using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IStockPurchaseService
{
    Task<int> RecordAsync(CreateStockPurchaseRequest request, int purchasedByUserId);
    Task<IEnumerable<StockPurchase>> GetRecentAsync(int take);
    Task<IEnumerable<StockPurchase>> GetByItemAsync(int itemId, int take);
}

public class StockPurchaseService : IStockPurchaseService
{
    private readonly IStockPurchaseRepository _repo;
    private readonly IItemRepository _items;

    public StockPurchaseService(IStockPurchaseRepository repo, IItemRepository items)
    {
        _repo = repo;
        _items = items;
    }

    public async Task<int> RecordAsync(CreateStockPurchaseRequest request, int purchasedByUserId)
    {
        var item = await _items.GetByIdAsync(request.ItemId)
            ?? throw new KeyNotFoundException($"Item {request.ItemId} not found.");
        if (item.ItemType != "RawIngredient")
            throw new ArgumentException($"'{item.Name}' is not a raw ingredient.");
        if (request.QuantityReceived <= 0)
            throw new ArgumentException("Quantity received must be greater than zero.");
        if (request.TotalCost < 0)
            throw new ArgumentException("Total cost can't be negative.");

        var purchase = new StockPurchase
        {
            ItemId = request.ItemId,
            QuantityReceived = request.QuantityReceived,
            TotalCost = request.TotalCost,
            PurchasedByUserId = purchasedByUserId,
            Notes = request.Notes,
        };
        return await _repo.CreateAsync(purchase);
    }

    public Task<IEnumerable<StockPurchase>> GetRecentAsync(int take) => _repo.GetRecentAsync(take);
    public Task<IEnumerable<StockPurchase>> GetByItemAsync(int itemId, int take) => _repo.GetByItemAsync(itemId, take);
}
