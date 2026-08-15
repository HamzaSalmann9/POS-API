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
public class DealsController : ControllerBase
{
    private readonly IDealService _service;
    private readonly IValidator<CreateDealRequest> _createValidator;
    private readonly IValidator<UpdateDealRequest> _updateValidator;
    private readonly IValidator<DealItemRequest> _dealItemValidator;

    public DealsController(
        IDealService service,
        IValidator<CreateDealRequest> createValidator,
        IValidator<UpdateDealRequest> updateValidator,
        IValidator<DealItemRequest> dealItemValidator)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _dealItemValidator = dealItemValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var deal = await _service.GetByIdAsync(id);
        return deal is null ? NotFound() : Ok(deal);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateDealRequest request)
    {
        if (await this.ValidateAsync(_createValidator, request) is IActionResult invalid) return invalid;
        var id = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdateDealRequest request)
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

    [HttpPost("{dealId:int}/items")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddItem(int dealId, DealItemRequest request)
    {
        if (await this.ValidateAsync(_dealItemValidator, request) is IActionResult invalid) return invalid;
        await _service.AddItemAsync(dealId, request);
        return NoContent();
    }

    [HttpDelete("items/{dealItemId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveItem(int dealItemId)
    {
        await _service.RemoveItemAsync(dealItemId);
        return NoContent();
    }
}
