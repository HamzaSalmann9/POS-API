using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IReportRepository
{
    Task<IEnumerable<ItemsSoldRow>> GetItemsSoldAsync(DateTime start, DateTime end);
    Task<IEnumerable<RevenueCostRow>> GetRevenueAndCostAsync(DateTime start, DateTime end);
    Task<IEnumerable<RawMaterialUsageRow>> GetRawMaterialUsageAsync(DateTime start, DateTime end);
    Task<IEnumerable<DailyCategorySalesRow>> GetDailyCategorySalesAsync(DateTime start, DateTime end);
    Task<IEnumerable<DailySummaryRow>> GetDailySummaryAsync(DateTime start, DateTime end);
    Task<IEnumerable<ItemsSoldBreakdownRow>> GetItemsSoldBreakdownAsync(DateTime start, DateTime end);
    Task<IEnumerable<DailyInventoryLedgerRow>> GetDailyInventoryLedgerAsync(DateTime start, DateTime end);
    Task<IEnumerable<PurchasesSummaryRow>> GetPurchasesSummaryAsync(DateTime start, DateTime end);
}

public class ReportRepository : IReportRepository
{
    private readonly IDbConnectionFactory _factory;
    public ReportRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<IEnumerable<ItemsSoldRow>> GetItemsSoldAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<ItemsSoldRow>(
            "sp_Report_ItemsSold", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RevenueCostRow>> GetRevenueAndCostAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<RevenueCostRow>(
            "sp_Report_RevenueAndCost", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RawMaterialUsageRow>> GetRawMaterialUsageAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<RawMaterialUsageRow>(
            "sp_Report_RawMaterialUsage", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DailyCategorySalesRow>> GetDailyCategorySalesAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<DailyCategorySalesRow>(
            "sp_Report_DailyCategorySales", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DailySummaryRow>> GetDailySummaryAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<DailySummaryRow>(
            "sp_Report_DailySummary", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ItemsSoldBreakdownRow>> GetItemsSoldBreakdownAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<ItemsSoldBreakdownRow>(
            "sp_Report_ItemsSoldBreakdown", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<DailyInventoryLedgerRow>> GetDailyInventoryLedgerAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<DailyInventoryLedgerRow>(
            "sp_Report_DailyInventoryLedger", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<PurchasesSummaryRow>> GetPurchasesSummaryAsync(DateTime start, DateTime end)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<PurchasesSummaryRow>(
            "sp_Report_PurchasesSummary", new { StartDate = start, EndDate = end },
            commandType: CommandType.StoredProcedure);
    }
}
