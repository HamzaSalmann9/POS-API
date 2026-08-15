using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Api.DTOs;
using POS.Api.Services;

namespace POS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request.Username, request.Password);
        if (result is null) return Unauthorized(new { message = "Invalid username or password." });
        return Ok(result);
    }

    [HttpPost("users")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
    {
        if (request.Role is not ("Admin" or "Cashier" or "StockManager"))
            return BadRequest(new { message = "Role must be Admin, Cashier, or StockManager." });

        var id = await _authService.CreateUserAsync(request.Username, request.Password, request.Role);
        return CreatedAtAction(nameof(CreateUser), new { id });
    }
}
