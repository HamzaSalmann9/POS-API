using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IStockCountRepository
{
    Task<(int Id, bool IsLowStock, decimal? PreviousQuantity)> CreateAsync(int itemId, decimal countedQuantity, int countedByUserId);
    Task<IEnumerable<StockCount>> GetRecentAsync(int take);
    Task<IEnumerable<StockCount>> GetByItemAsync(int itemId, int take);
    Task<IEnumerable<ReconciliationRow>> GetReconciliationAsync(DateTime start, DateTime end);
}

internal class StockCountCreateResult
{
    public int Id { get; set; }
    public bool IsLowStock { get; set; }
    public decimal? PreviousQuantity { get; set; }
}

public class StockCountRepository : IStockCountRepository
{
    private readonly IDbConnectionFactory _factory;
    public StockCountRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<(int Id, bool IsLowStock, decimal? PreviousQuantity)> CreateAsync(
        int itemId, decimal countedQuantity, int countedByUserId)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("ItemId", itemId);
        p.Add("CountedQuantity", countedQuantity);
        p.Add("CountedByUserId", countedByUserId);
        var result = await conn.QueryFirstAsync<StockCountCreateResult>(
            "sp_StockCount_Create", p, commandType: CommandType.StoredProcedure);
        return (result.Id, result.IsLowStock, result.PreviousQuantity);
    }

    public async Task<IEnumerable<StockCount>> GetRecentAsync(int take)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<StockCount>(
            "sp_StockCount_GetRecent", new { Take = take },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<StockCount>> GetByItemAsync(int itemId, int take)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<StockCount>(
            "sp_StockCount_GetByItem", new { ItemId = itemId, Take = take },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ReconciliationRow>> GetReconciliationAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<ReconciliationRow>(
            "sp_StockCount_GetReconciliation", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }
}
