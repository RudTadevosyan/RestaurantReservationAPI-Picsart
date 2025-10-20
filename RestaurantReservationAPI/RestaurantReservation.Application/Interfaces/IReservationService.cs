using RestaurantReservation.Domain.Entities;
using RestaurantReservation.Shared.DTOs.Reservation;

namespace RestaurantReservation.Application.Interfaces;

public interface IReservationService
{
    Task<ReservationDto> GetByIdAsync(int id);
    Task<IEnumerable<ReservationDto>> GetAllAsync();
    Task<ReservationDto> AddAsync(CreateReservationDto reservationDto);
    Task<ReservationDto> UpdateAsync(int id, UpdateReservationDto reservationDto);
    Task DeleteAsync(int id);
    Task<ReservationDto> ChangeStatusAsync(int id, StatusEnum status);

}