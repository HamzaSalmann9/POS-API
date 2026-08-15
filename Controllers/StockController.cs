using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Api.DTOs;
using POS.Api.Services;
using POS.Api.Validators;

namespace POS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,StockManager")]
public class StockController : ControllerBase
{
    private readonly IStockCountService _countService;
    private readonly IStockPurchaseService _purchaseService;
    private readonly IValidator<CreateStockCountRequest> _countValidator;
    private readonly IValidator<CreateStockPurchaseRequest> _purchaseValidator;

    public StockController(
        IStockCountService countService,
        IStockPurchaseService purchaseService,
        IValidator<CreateStockCountRequest> countValidator,
        IValidator<CreateStockPurchaseRequest> purchaseValidator)
    {
        _countService = countService;
        _purchaseService = purchaseService;
        _countValidator = countValidator;
        _purchaseValidator = purchaseValidator;
    }

    private int CurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : throw new UnauthorizedAccessException();
    }

    [HttpPost("count")]
    public async Task<IActionResult> RecordCount(CreateStockCountRequest request)
    {
        if (await this.ValidateAsync(_countValidator, request) is IActionResult invalid) return invalid;
        var result = await _countService.RecordAsync(request, CurrentUserId());
        return Ok(new { id = result.Id, isLowStock = result.IsLowStock, previousQuantity = result.PreviousQuantity });
    }

    [HttpGet("counts/recent")]
    public async Task<IActionResult> GetRecentCounts([FromQuery] int take = 100) =>
        Ok(await _countService.GetRecentAsync(take));

    [HttpGet("counts/item/{itemId:int}")]
    public async Task<IActionResult> GetCountsByItem(int itemId, [FromQuery] int take = 30) =>
        Ok(await _countService.GetByItemAsync(itemId, take));

    [HttpGet("counts/reconciliation")]
    public async Task<IActionResult> GetReconciliation([FromQuery] DateTime start, [FromQuery] DateTime end) =>
        Ok(await _countService.GetReconciliationAsync(start, end));

    [HttpPost("purchases")]
    public async Task<IActionResult> RecordPurchase(CreateStockPurchaseRequest request)
    {
        if (await this.ValidateAsync(_purchaseValidator, request) is IActionResult invalid) return invalid;
        var id = await _purchaseService.RecordAsync(request, CurrentUserId());
        return Ok(new { id });
    }

    [HttpGet("purchases/recent")]
    public async Task<IActionResult> GetRecentPurchases([FromQuery] int take = 100) =>
        Ok(await _purchaseService.GetRecentAsync(take));

    [HttpGet("purchases/item/{itemId:int}")]
    public async Task<IActionResult> GetPurchasesByItem(int itemId, [FromQuery] int take = 30) =>
        Ok(await _purchaseService.GetByItemAsync(itemId, take));
}
