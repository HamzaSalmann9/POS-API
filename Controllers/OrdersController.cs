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
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    private readonly IValidator<OpenOrderRequest> _openValidator;
    private readonly IValidator<OrderLineRequest> _lineValidator;
    private readonly IValidator<CreateKotRequest> _kotValidator;
    private readonly IValidator<CheckoutOrderRequest> _checkoutValidator;

    public OrdersController(
        IOrderService service,
        IValidator<OpenOrderRequest> openValidator,
        IValidator<OrderLineRequest> lineValidator,
        IValidator<CreateKotRequest> kotValidator,
        IValidator<CheckoutOrderRequest> checkoutValidator)
    {
        _service = service;
        _openValidator = openValidator;
        _lineValidator = lineValidator;
        _kotValidator = kotValidator;
        _checkoutValidator = checkoutValidator;
    }

    private int CurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : throw new UnauthorizedAccessException();
    }

    // Open a new tab (table number optional, but must be unique among open tabs)
    [HttpPost("open")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Open(OpenOrderRequest request)
    {
        if (await this.ValidateAsync(_openValidator, request) is IActionResult invalid) return invalid;
        var order = await _service.OpenAsync(request, CurrentUserId());
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // All currently-open tabs, for the active-orders board. Optional filters by
    // table number or order number (both partial/case-insensitive match).
    [HttpGet("open")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> GetOpen([FromQuery] string? tableNumber, [FromQuery] string? orderNumber)
    {
        var orders = await _service.GetOpenAsync();

        if (!string.IsNullOrWhiteSpace(tableNumber))
            orders = orders.Where(o => o.TableNumber?.Contains(tableNumber, StringComparison.OrdinalIgnoreCase) ?? false);

        if (!string.IsNullOrWhiteSpace(orderNumber))
            orders = orders.Where(o => o.OrderNumber.Contains(orderNumber, StringComparison.OrdinalIgnoreCase));

        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Cashier,StockManager")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _service.GetByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    // Add a single item/deal line directly to an already-open tab (bumps quantity
    // if that same item/deal is already on the order)
    [HttpPost("{id:int}/lines")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> AddLine(int id, OrderLineRequest request)
    {
        if (await this.ValidateAsync(_lineValidator, request) is IActionResult invalid) return invalid;
        var order = await _service.AddLineAsync(id, request);
        return Ok(order);
    }

    // KOT: send a batch of selected items to the kitchen. Each line here is always a
    // fresh line (never merged into an earlier KOT's line) so kitchen staff can tell a
    // second round apart from the first.
    [HttpPost("{id:int}/kot")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> PrintKot(int id, CreateKotRequest request)
    {
        if (await this.ValidateAsync(_kotValidator, request) is IActionResult invalid) return invalid;
        var (kotNumber, order) = await _service.PrintKotAsync(id, request);
        return Ok(new { kotNumber, order });
    }

    [HttpDelete("lines/{lineId:int}")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> RemoveLine(int lineId)
    {
        await _service.RemoveLineAsync(lineId);
        return NoContent();
    }

    // Finalize the tab: compute totals, take payment, close it out
    [HttpPost("{id:int}/checkout")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Checkout(int id, CheckoutOrderRequest request)
    {
        if (await this.ValidateAsync(_checkoutValidator, request) is IActionResult invalid) return invalid;
        var order = await _service.CheckoutAsync(id, request);
        return Ok(order);
    }

    // Public receipt lookup — this is what the QR code on the printed receipt points to.
    [HttpGet("receipt/{orderNumber}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByNumber(string orderNumber)
    {
        var order = await _service.GetByNumberAsync(orderNumber);
        return order is null ? NotFound() : Ok(order);
    }

    // Completed orders within a date range — order history screen
    [HttpGet("history")]
    [Authorize(Roles = "Admin,Cashier,StockManager")]
    public async Task<IActionResult> GetHistory(
        [FromQuery] DateTime start,
        [FromQuery] DateTime end,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25) =>
        Ok(await _service.GetHistoryAsync(start, end, new PagingQuery(page, pageSize)));
}
