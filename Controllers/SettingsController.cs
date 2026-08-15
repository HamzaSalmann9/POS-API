using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Api.DTOs;
using POS.Api.Services;
using POS.Api.Validators;

namespace POS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly ISettingsService _service;
    private readonly IValidator<UpdateSettingRequest> _validator;

    public SettingsController(ISettingsService service, IValidator<UpdateSettingRequest> validator)
    {
        _service = service;
        _validator = validator;
    }

    // Public: shop name/address/tax rate aren't sensitive, and the receipt page
    // (reached by scanning a QR code, no login) needs to read them too.
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpPut("{key}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Set(string key, UpdateSettingRequest request)
    {
        if (await this.ValidateAsync(_validator, request) is IActionResult invalid) return invalid;
        await _service.SetAsync(key, request.Value);
        return NoContent();
    }
}
