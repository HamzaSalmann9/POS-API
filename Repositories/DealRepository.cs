using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IDealRepository
{
    Task<int> CreateAsync(string name, decimal price);
    Task UpdateAsync(int id, string name, decimal price, bool isActive);
    Task AddItemAsync(int dealId, int itemId, decimal quantity);
    Task RemoveItemAsync(int dealItemId);
    Task<IEnumerable<Deal>> GetAllAsync();
    Task<Deal?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
}

public class DealRepository : IDealRepository
{
    private readonly IDbConnectionFactory _factory;
    public DealRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> CreateAsync(string name, decimal price)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("Name", name);
        p.Add("Price", price);
        return await conn.ExecuteScalarAsync<int>(
            "sp_Deal_Create", p, commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(int id, string name, decimal price, bool isActive)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_Deal_Update", new { Id = id, Name = name, Price = price, IsActive = isActive },
            commandType: CommandType.StoredProcedure);
    }

    public async Task AddItemAsync(int dealId, int itemId, decimal quantity)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_Deal_AddItem", new { DealId = dealId, ItemId = itemId, Quantity = quantity },
            commandType: CommandType.StoredProcedure);
    }

    public async Task RemoveItemAsync(int dealItemId)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_Deal_RemoveItem", new { DealItemId = dealItemId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<Deal>> GetAllAsync()
    {
        using var conn = _factory.CreateConnection();
        using var multi = await conn.QueryMultipleAsync(
            "sp_Deal_GetAll", commandType: CommandType.StoredProcedure);

        var deals = (await multi.ReadAsync<Deal>()).ToList();
        var items = (await multi.ReadAsync<DealItem>()).ToList();

        foreach (var deal in deals)
            deal.Items = items.Where(i => i.DealId == deal.Id).ToList();

        return deals;
    }

    public async Task<Deal?> GetByIdAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        using var multi = await conn.QueryMultipleAsync(
            "sp_Deal_GetById", new { Id = id }, commandType: CommandType.StoredProcedure);

        var deal = await multi.ReadFirstOrDefaultAsync<Deal>();
        if (deal is null) return null;

        deal.Items = (await multi.ReadAsync<DealItem>()).ToList();
        return deal;
    }

    public async Task DeleteAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_Deal_Delete", new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}
