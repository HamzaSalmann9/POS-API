using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Api.DTOs;
using POS.Api.Services;
using POS.Api.Validators;

namespace POS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly IItemService _service;
    private readonly IValidator<CreateItemRequest> _createValidator;
    private readonly IValidator<UpdateItemRequest> _updateValidator;

    public ItemsController(
        IItemService service,
        IValidator<CreateItemRequest> createValidator,
        IValidator<UpdateItemRequest> updateValidator)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? itemType,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25)
    {
        var result = await _service.GetAllAsync(itemType, search, new PagingQuery(page, pageSize));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("low-stock")]
    [Authorize(Roles = "Admin,StockManager")]
    public async Task<IActionResult> GetLowStock() => Ok(await _service.GetLowStockAsync());

    [HttpPost]
    [Authorize(Roles = "Admin,StockManager")]
    public async Task<IActionResult> Create(CreateItemRequest request)
    {
        if (await this.ValidateAsync(_createValidator, request) is IActionResult invalid) return invalid;
        var id = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,StockManager")]
    public async Task<IActionResult> Update(int id, UpdateItemRequest request)
    {
        if (await this.ValidateAsync(_updateValidator, request) is IActionResult invalid) return invalid;
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
