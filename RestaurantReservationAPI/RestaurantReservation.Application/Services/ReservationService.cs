using AutoMapper;
using RestaurantReservation.Application.Interfaces;
using RestaurantReservation.Domain.CustomExceptions;
using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Domain.Interfaces;
using RestaurantReservation.Shared.DTOs.Reservation;

namespace RestaurantReservation.Application.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ITableRepository _tableRepository;
    private readonly IMapper _mapper;

    public ReservationService(IReservationRepository reservationRepository, ITableRepository tableRepository, IMapper mapper)
    {
        _reservationRepository = reservationRepository;
        _tableRepository = tableRepository;
        _mapper = mapper;
    }

    public async Task<ReservationDto> GetByIdAsync(int id)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id) 
                          ?? throw new NotFoundException($"Reservation with id {id} not found");

        return _mapper.Map<ReservationDto>(reservation) ?? throw new InvalidOperationException("Could not Map");
    }

    public async Task<IEnumerable<ReservationDto>> GetAllAsync()
    {
        var reservations = await _reservationRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<ReservationDto>>(reservations) ?? throw new InvalidOperationException("Could not Map");
    }

    public async Task<ReservationDto> AddAsync(CreateReservationDto reservationDto)
    {
        var table = await _tableRepository.GetByIdAsync(reservationDto.TableId) 
                    ?? throw new NotFoundException($"Table with id {reservationDto.TableId} not found");

        if (table.IsReserved)
            throw new DomainException("Table is already reserved");

        var reservation = _mapper.Map<Reservation>(reservationDto) ?? throw new InvalidOperationException("Could not Map");
        table.IsReserved = true;

        await _reservationRepository.AddAsync(reservation);
        await _reservationRepository.SaveChangesAsync();

        return _mapper.Map<ReservationDto>(reservation) ?? throw new InvalidOperationException("Could not Map");
    }

    public async Task<ReservationDto> UpdateAsync(int id, UpdateReservationDto reservationDto)
    {
        var existingReservation = await _reservationRepository.GetByIdAsync(id) 
                                  ?? throw new NotFoundException($"Reservation with id {id} not found");

        var oldTable = await _tableRepository.GetByIdAsync(existingReservation.TableId);
        var newTable = await _tableRepository.GetByIdAsync(reservationDto.TableId) 
                       ?? throw new NotFoundException($"Table with id {reservationDto.TableId} not found");

        if (newTable.IsReserved && newTable.TableId != existingReservation.TableId)
            throw new DomainException("Table is already reserved");

        if (existingReservation.TableId != newTable.TableId && oldTable != null)
            oldTable.IsReserved = false;

        _mapper.Map(reservationDto, existingReservation);

        newTable.IsReserved = true;

        await _reservationRepository.UpdateAsync(existingReservation);
        await _reservationRepository.SaveChangesAsync();

        return _mapper.Map<ReservationDto>(existingReservation) ?? throw new InvalidOperationException("Could not Map");
    }

    public async Task DeleteAsync(int id)
    {
        var existingReservation = await _reservationRepository.GetByIdAsync(id) 
                                  ?? throw new NotFoundException($"Reservation with id {id} not found");

        var table = await _tableRepository.GetByIdAsync(existingReservation.TableId);
        if (table != null) table.IsReserved = false;

        await _reservationRepository.DeleteAsync(existingReservation);
        await _reservationRepository.SaveChangesAsync();
    }

    public async Task<ReservationDto> ChangeStatusAsync(int id, StatusEnum status)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id) 
                          ?? throw new NotFoundException($"Reservation with id {id} not found");

        var table = await _tableRepository.GetByIdAsync(reservation.TableId);

        if (status == StatusEnum.Canceled && table != null)
            table.IsReserved = false;
        else if (status == StatusEnum.Confirmed && table != null)
            table.IsReserved = true;

        reservation.Status = status;

        await _reservationRepository.UpdateAsync(reservation);
        await _reservationRepository.SaveChangesAsync();

        return _mapper.Map<ReservationDto>(reservation) ?? throw new InvalidOperationException("Could not Map");
    }
}
