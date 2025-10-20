using UserService.Shared.DTOs;

namespace UserService.Domain.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task DeleteUserAsync(DeleteUserDto dto);
}