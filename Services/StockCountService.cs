using POS.Api.DTOs;
using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IStockCountService
{
    Task<(int Id, bool IsLowStock, decimal? PreviousQuantity)> RecordAsync(CreateStockCountRequest request, int countedByUserId);
    Task<IEnumerable<StockCount>> GetRecentAsync(int take);
    Task<IEnumerable<StockCount>> GetByItemAsync(int itemId, int take);
    Task<IEnumerable<ReconciliationRow>> GetReconciliationAsync(DateTime start, DateTime end);
}

public class StockCountService : IStockCountService
{
    private readonly IStockCountRepository _repo;
    private readonly IItemRepository _items;

    public StockCountService(IStockCountRepository repo, IItemRepository items)
    {
        _repo = repo;
        _items = items;
    }

    public async Task<(int Id, bool IsLowStock, decimal? PreviousQuantity)> RecordAsync(
        CreateStockCountRequest request, int countedByUserId)
    {
        var item = await _items.GetByIdAsync(request.ItemId)
            ?? throw new KeyNotFoundException($"Item {request.ItemId} not found.");
        if (item.ItemType != "RawIngredient")
            throw new ArgumentException($"'{item.Name}' is not a raw ingredient and doesn't get a stock count.");
        if (request.CountedQuantity < 0)
            throw new ArgumentException("Counted quantity can't be negative.");

        return await _repo.CreateAsync(request.ItemId, request.CountedQuantity, countedByUserId);
    }

    public Task<IEnumerable<StockCount>> GetRecentAsync(int take) => _repo.GetRecentAsync(take);
    public Task<IEnumerable<StockCount>> GetByItemAsync(int itemId, int take) => _repo.GetByItemAsync(itemId, take);
    public Task<IEnumerable<ReconciliationRow>> GetReconciliationAsync(DateTime start, DateTime end) =>
        _repo.GetReconciliationAsync(start, end);
}
