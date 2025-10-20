using RestaurantReservation.Shared.DTOs.Table;

namespace RestaurantReservation.Application.Interfaces;

public interface ITableService
{
    public Task<TableDto> GetByIdAsync(int tableId);
    public Task<IEnumerable<TableDto>> GetAllAsync();
    public Task<TableDto> AddAsync(CreateTableDto tableDto);
    public Task<TableDto> UpdateAsync(int id, UpdateTableDto tableDto);
    public Task DeleteAsync(int id);
}