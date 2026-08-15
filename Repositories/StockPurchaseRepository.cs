using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IStockPurchaseRepository
{
    Task<int> CreateAsync(StockPurchase purchase);
    Task<IEnumerable<StockPurchase>> GetRecentAsync(int take);
    Task<IEnumerable<StockPurchase>> GetByItemAsync(int itemId, int take);
}

public class StockPurchaseRepository : IStockPurchaseRepository
{
    private readonly IDbConnectionFactory _factory;
    public StockPurchaseRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> CreateAsync(StockPurchase purchase)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("ItemId", purchase.ItemId);
        p.Add("QuantityReceived", purchase.QuantityReceived);
        p.Add("TotalCost", purchase.TotalCost);
        p.Add("PurchasedByUserId", purchase.PurchasedByUserId);
        p.Add("Notes", purchase.Notes);
        return await conn.ExecuteScalarAsync<int>(
            "sp_StockPurchase_Create", p, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<StockPurchase>> GetRecentAsync(int take)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<StockPurchase>(
            "sp_StockPurchase_GetRecent", new { Take = take },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<StockPurchase>> GetByItemAsync(int itemId, int take)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<StockPurchase>(
            "sp_StockPurchase_GetByItem", new { ItemId = itemId, Take = take },
            commandType: CommandType.StoredProcedure);
    }
}
