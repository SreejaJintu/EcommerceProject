using ClothingCommerce.Api.DTOs.Auth;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace ClothingCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: api/Auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);

        return Ok(new
        {
            success = true,
            message = "Registration successful.",
            data = result
        });
    }

    // POST: api/Auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)



    {
        var result = await _authService.LoginAsync(dto);

        return Ok(new
        {
            success = true,
            message = "Login successful.",
            data = result
        });
    }


    [Authorize]
[HttpGet("me")]
public async Task<IActionResult> GetMyProfile()
{
    var customerIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(customerIdValue, out int customerId))
        return Unauthorized();

    var profile = await _authService.GetProfileAsync(customerId);

    return Ok(new
    {
        success = true,
        data = profile
    });
}
}
