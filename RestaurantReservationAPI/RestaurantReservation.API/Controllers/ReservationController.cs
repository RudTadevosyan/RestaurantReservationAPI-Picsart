using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservation.Application.Interfaces;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Shared.DTOs.Reservation;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllReservations()
    {
        var reservations = await _reservationService.GetAllAsync();
        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetReservationById(int id)
    {
        var reservation = await _reservationService.GetByIdAsync(id);
        return Ok(reservation);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Client")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddReservation([FromBody] CreateReservationDto reservationDto)
    {
        if(!ModelState.IsValid) return BadRequest(ModelState);
        
        var reservation = await _reservationService.AddAsync(reservationDto);
        return Ok(reservation);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> UpdateReservation(int id, [FromBody] UpdateReservationDto reservationDto)
    {
        if(!ModelState.IsValid) return BadRequest(ModelState);
        
        var reservation = await _reservationService.UpdateAsync(id, reservationDto);
        return Ok(reservation);
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeStatus(int id, [FromQuery] string status)
    {
        if (!Enum.TryParse<StatusEnum>(status, true, out var parsedStatus))
            return BadRequest($"Invalid status. Allowed values: {string.Join(", ", Enum.GetNames(typeof(StatusEnum)))}");
        
        var reservation = await _reservationService.ChangeStatusAsync(id, parsedStatus);
        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> DeleteReservation(int id)
    {
        await _reservationService.DeleteAsync(id);
        return Ok();
    }
}