using POS.Api.DTOs;
using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IItemService
{
    Task<int> CreateAsync(CreateItemRequest request);
    Task UpdateAsync(int id, UpdateItemRequest request);
    Task<PagedResult<Item>> GetAllAsync(string? itemType, string? search, PagingQuery paging);
    Task<Item?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
    Task<IEnumerable<Item>> GetLowStockAsync();
}

public class ItemService : IItemService
{
    private readonly IItemRepository _repo;
    public ItemService(IItemRepository repo) => _repo = repo;

    public async Task<int> CreateAsync(CreateItemRequest r)
    {
        if (r.ItemType is not ("RawIngredient" or "Product"))
            throw new ArgumentException("ItemType must be 'RawIngredient' or 'Product'.");

        if (await _repo.ExistsByNameAsync(r.Name, null))
            throw new ArgumentException($"An item named '{r.Name}' already exists.");

        var item = new Item
        {
            Name = r.Name,
            ItemType = r.ItemType,
            Unit = r.Unit,
            Category = r.Category,
            Price = r.Price,
            CurrentQuantity = r.CurrentQuantity,
            LowStockThreshold = r.LowStockThreshold,
        };
        return await _repo.CreateAsync(item);
    }

    public async Task UpdateAsync(int id, UpdateItemRequest r)
    {
        var existing = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Item {id} not found.");

        if (await _repo.ExistsByNameAsync(r.Name, id))
            throw new ArgumentException($"An item named '{r.Name}' already exists.");

        existing.Name = r.Name;
        existing.Unit = r.Unit;
        existing.Category = r.Category;
        existing.Price = r.Price;
        existing.LowStockThreshold = r.LowStockThreshold;
        existing.IsActive = r.IsActive;

        await _repo.UpdateAsync(existing);
    }

    public async Task<PagedResult<Item>> GetAllAsync(string? itemType, string? search, PagingQuery paging)
    {
        var items = (await _repo.GetAllAsync(itemType)).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            items = items.Where(i =>
                i.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (i.Category?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var materialized = items.ToList();
        var page = paging.SafePage;
        var pageSize = paging.SafePageSize;

        return new PagedResult<Item>
        {
            Items = materialized.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = materialized.Count,
        };
    }

    public Task<Item?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task<IEnumerable<Item>> GetLowStockAsync() => _repo.GetLowStockAsync();
}
