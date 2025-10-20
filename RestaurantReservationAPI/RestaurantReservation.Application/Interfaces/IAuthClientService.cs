using UserService.Shared.DTOs;

namespace RestaurantReservation.Application.Interfaces;

public interface IAuthClientService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
}