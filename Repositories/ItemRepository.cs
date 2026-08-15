using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IItemRepository
{
    Task<int> CreateAsync(Item item);
    Task UpdateAsync(Item item);
    Task<IEnumerable<Item>> GetAllAsync(string? itemType);
    Task<Item?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
    Task<IEnumerable<Item>> GetLowStockAsync();
    Task<bool> ExistsByNameAsync(string name, int? excludeId);
}

public class ItemRepository : IItemRepository
{
    private readonly IDbConnectionFactory _factory;
    public ItemRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> CreateAsync(Item item)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("Name", item.Name);
        p.Add("ItemType", item.ItemType);
        p.Add("Unit", item.Unit);
        p.Add("Category", item.Category);
        p.Add("Price", item.Price);
        p.Add("CurrentQuantity", item.CurrentQuantity);
        p.Add("LowStockThreshold", item.LowStockThreshold);
        return await conn.ExecuteScalarAsync<int>(
            "sp_Item_Create", p, commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(Item item)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("Id", item.Id);
        p.Add("Name", item.Name);
        p.Add("Unit", item.Unit);
        p.Add("Category", item.Category);
        p.Add("Price", item.Price);
        p.Add("LowStockThreshold", item.LowStockThreshold);
        p.Add("IsActive", item.IsActive);
        await conn.ExecuteAsync(
            "sp_Item_Update", p, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<Item>> GetAllAsync(string? itemType)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<Item>(
            "sp_Item_GetAll", new { ItemType = itemType },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Item>(
            "sp_Item_GetById", new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(int id)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_Item_Delete", new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<Item>> GetLowStockAsync()
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<Item>(
            "sp_Item_GetLowStock", commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId)
    {
        using var conn = _factory.CreateConnection();
        return await conn.ExecuteScalarAsync<bool>(
            "sp_Item_ExistsByName", new { Name = name, ExcludeId = excludeId },
            commandType: CommandType.StoredProcedure);
    }
}
