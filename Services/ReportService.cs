using POS.Api.Models;
using POS.Api.Repositories;

namespace POS.Api.Services;

public interface IReportService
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

public class ReportService : IReportService
{
    private readonly IReportRepository _repo;
    public ReportService(IReportRepository repo) => _repo = repo;

    public Task<IEnumerable<ItemsSoldRow>> GetItemsSoldAsync(DateTime start, DateTime end) =>
        _repo.GetItemsSoldAsync(start, end);

    public Task<IEnumerable<RevenueCostRow>> GetRevenueAndCostAsync(DateTime start, DateTime end) =>
        _repo.GetRevenueAndCostAsync(start, end);

    public Task<IEnumerable<RawMaterialUsageRow>> GetRawMaterialUsageAsync(DateTime start, DateTime end) =>
        _repo.GetRawMaterialUsageAsync(start, end);

    public Task<IEnumerable<DailyCategorySalesRow>> GetDailyCategorySalesAsync(DateTime start, DateTime end) =>
        _repo.GetDailyCategorySalesAsync(start, end);

    public Task<IEnumerable<DailySummaryRow>> GetDailySummaryAsync(DateTime start, DateTime end) =>
        _repo.GetDailySummaryAsync(start, end);

    public Task<IEnumerable<ItemsSoldBreakdownRow>> GetItemsSoldBreakdownAsync(DateTime start, DateTime end) =>
        _repo.GetItemsSoldBreakdownAsync(start, end);

    public Task<IEnumerable<DailyInventoryLedgerRow>> GetDailyInventoryLedgerAsync(DateTime start, DateTime end) =>
        _repo.GetDailyInventoryLedgerAsync(start, end);

    public Task<IEnumerable<PurchasesSummaryRow>> GetPurchasesSummaryAsync(DateTime start, DateTime end) =>
        _repo.GetPurchasesSummaryAsync(start, end);
}
