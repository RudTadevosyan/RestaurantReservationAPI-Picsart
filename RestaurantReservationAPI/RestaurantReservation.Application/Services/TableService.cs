using AutoMapper;
using RestaurantReservation.Application.Interfaces;
using RestaurantReservation.Domain.CustomExceptions;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Domain.Interfaces;
using RestaurantReservation.Shared.DTOs.Table;

namespace RestaurantReservation.Application.Services;

public class TableService : ITableService
{
    private readonly ITableRepository _tableRepository;
    private readonly IMapper _mapper;

    public TableService(ITableRepository tableRepository, IMapper mapper)
    {
        _tableRepository = tableRepository;
        _mapper = mapper;
    }

    public async Task<TableDto> GetByIdAsync(int tableId)
    {
        var table = await _tableRepository.GetByIdAsync(tableId) ??
                    throw new NotFoundException($"The table with id {tableId} does not found");
        
        return _mapper.Map<TableDto>(table) ?? throw new InvalidOperationException("Mapping issues");
    }

    public async Task<IEnumerable<TableDto>> GetAllAsync()
    {
        var tables = await _tableRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<TableDto>>(tables) ?? throw new InvalidOperationException("Mapping issues");
    }

    public async Task<TableDto> AddAsync(CreateTableDto tableDto)
    {
        var table = _mapper.Map<Table>(tableDto) ?? throw new InvalidOperationException("Mapping issues");
        
        await _tableRepository.AddAsync(table);
        await _tableRepository.SaveChangesAsync();
        
        return _mapper.Map<TableDto>(table) ?? throw new InvalidOperationException("Mapping issues");
    }

    public async Task<TableDto> UpdateAsync(int id, UpdateTableDto tableDto)
    {
        var existing = await _tableRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"The table with id {id} does not found");

        _mapper.Map(tableDto, existing);
        
        await _tableRepository.UpdateAsync(existing);
        await _tableRepository.SaveChangesAsync();
        
        return _mapper.Map<TableDto>(existing) ?? throw new InvalidOperationException("Mapping issues");
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _tableRepository.GetByIdAsync(id)
                       ?? throw new NotFoundException($"The table with id {id} does not found");    
        
        if(existing.IsReserved)
            throw new DomainException("Table is reserved can't be deleted");
        
        await _tableRepository.DeleteAsync(existing);
        await _tableRepository.SaveChangesAsync();
    }
}