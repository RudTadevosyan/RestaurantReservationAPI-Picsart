using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservation.Application.Interfaces;
using RestaurantReservation.Shared.DTOs.Table;

namespace RestaurantReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class TableController : ControllerBase
{
    private readonly ITableService _tableService;

    public TableController(ITableService tableService)
    {
        _tableService = tableService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllTables()
    {
        var tables = await _tableService.GetAllAsync();
        return Ok(tables);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetTableById(int id)
    {
        var table = await _tableService.GetByIdAsync(id);
        return Ok(table);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTable([FromBody] CreateTableDto createTableDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var table = await _tableService.AddAsync(createTableDto);
        return Ok(table);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateTable(int id, [FromBody] UpdateTableDto updateTableDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        
        var table = await _tableService.UpdateAsync(id, updateTableDto);
        return Ok(table);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTable(int id)
    {
        await _tableService.DeleteAsync(id);
        return Ok();
    }
}