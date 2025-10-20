using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Domain.Interfaces;
using UserService.Shared.DTOs;

namespace UserService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);

        if (registerDto.Role is not "Admin" and "Client")
        {
            throw new Exception("Invalid role, Role must be 'Admin', 'Client'");
        }
        
        var response = await _authService.RegisterAsync(registerDto);
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var response = await _authService.LoginAsync(loginDto);
        return Ok(response);
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteUserDto deleteUserDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);

        await _authService.DeleteUserAsync(deleteUserDto);
        return Ok();
    }
}