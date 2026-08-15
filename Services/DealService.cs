using POS.Api.DTOs;
using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IDealService
{
    Task<int> CreateAsync(CreateDealRequest request);
    Task UpdateAsync(int id, UpdateDealRequest request);
    Task<IEnumerable<Deal>> GetAllAsync();
    Task<Deal?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
    Task AddItemAsync(int dealId, DealItemRequest request);
    Task RemoveItemAsync(int dealItemId);
}

public class DealService : IDealService
{
    private readonly IDealRepository _repo;
    public DealService(IDealRepository repo) => _repo = repo;

    public async Task<int> CreateAsync(CreateDealRequest r)
    {
        var dealId = await _repo.CreateAsync(r.Name, r.Price);
        foreach (var item in r.Items)
            await _repo.AddItemAsync(dealId, item.ItemId, item.Quantity);
        return dealId;
    }

    public Task UpdateAsync(int id, UpdateDealRequest r) =>
        _repo.UpdateAsync(id, r.Name, r.Price, r.IsActive);

    public Task<IEnumerable<Deal>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Deal?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task AddItemAsync(int dealId, DealItemRequest r) => _repo.AddItemAsync(dealId, r.ItemId, r.Quantity);
    public Task RemoveItemAsync(int dealItemId) => _repo.RemoveItemAsync(dealItemId);
}
