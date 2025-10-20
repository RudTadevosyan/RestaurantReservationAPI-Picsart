using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("open")]
    public string Get()
    {
        return "Open endpoint";
    }

    [HttpGet("authorize")]
    [Authorize]
    public string Gett()
    {
        return "Authorized endpoint";
    }
    
    [HttpGet("admin_client")]
    [Authorize(Roles = "Admin,Client")]
    public string Get2()
    {
        return "endpoint for both admin and client";
    }

    [HttpGet("client")]
    [Authorize(Roles = "Client")]
    public string Get3()
    {
        return "endpoint for client";
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public string Get4()
    {
        return "endpoint for admin";
    }
}