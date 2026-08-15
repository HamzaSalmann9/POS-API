using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Api.Services;

namespace POS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,StockManager")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;
    private readonly IReportEmailService _emailService;

    public ReportsController(IReportService service, IReportEmailService emailService)
    {
        _service = service;
        _emailService = emailService;
    }

    [HttpGet("items-sold")]
    public async Task<IActionResult> GetItemsSold([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetItemsSoldAsync(start, end));

    [HttpGet("revenue-cost")]
    public async Task<IActionResult> GetRevenueAndCost([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetRevenueAndCostAsync(start, end));

    [HttpGet("raw-material-usage")]
    public async Task<IActionResult> GetRawMaterialUsage([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetRawMaterialUsageAsync(start, end));

    [HttpGet("daily-category-sales")]
    public async Task<IActionResult> GetDailyCategorySales([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetDailyCategorySalesAsync(start, end));

    [HttpGet("daily-summary")]
    public async Task<IActionResult> GetDailySummary([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetDailySummaryAsync(start, end));

    [HttpGet("items-sold-breakdown")]
    public async Task<IActionResult> GetItemsSoldBreakdown([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetItemsSoldBreakdownAsync(start, end));

    [HttpGet("daily-inventory-ledger")]
    public async Task<IActionResult> GetDailyInventoryLedger([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetDailyInventoryLedgerAsync(start, end));

    [HttpGet("purchases-summary")]
    public async Task<IActionResult> GetPurchasesSummary([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _service.GetPurchasesSummaryAsync(start, end));

    // Manual "send now" — same workbook/recipients the scheduled job uses, triggered
    // on demand instead of waiting for the daily/weekly/monthly timer.
    [HttpPost("email")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SendReportEmail([FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] string label = "Manual")
    {
        var count = await _emailService.SendReportEmailAsync(start, end, label);
        if (count == 0)
            return BadRequest(new { message = "No report recipients configured — add some in Settings first." });
        return Ok(new { message = $"Sent to {count} recipient(s)." });
    }
}
