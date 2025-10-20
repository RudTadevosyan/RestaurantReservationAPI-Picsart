using Microsoft.AspNetCore.Mvc;
using RestaurantReservation.Application.Interfaces;
using UserService.Shared.DTOs;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthClientService _authClientService;

    public AuthController(IAuthClientService authClientService)
    {
        _authClientService = authClientService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var response = await _authClientService.LoginAsync(loginDto);
        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var response = await _authClientService.RegisterAsync(registerDto);
        return Ok(response);
    }
}