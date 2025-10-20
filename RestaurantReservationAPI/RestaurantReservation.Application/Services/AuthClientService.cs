using System.Net.Http.Json;
using RestaurantReservation.Application.Interfaces;
using RestaurantReservation.Domain.CustomExceptions;
using UserService.Shared.DTOs;

namespace RestaurantReservation.Application.Services;

public class AuthClientService : IAuthClientService
{
    private readonly HttpClient _httpClient;

    public AuthClientService(IHttpClientFactory httpClient)
    {
        _httpClient = httpClient.CreateClient("UserServiceClient");
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<AuthResponseDto>()
                ?? throw new ApplicationException("Failed to login");
        }
        
        var content = await response.Content.ReadAsStringAsync();
        throw new RemoteServiceException((int)response.StatusCode, content);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerDto);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<AuthResponseDto>() 
                   ?? throw new InvalidOperationException();
        }
        
        var content = await response.Content.ReadAsStringAsync();
        throw new RemoteServiceException((int)response.StatusCode, content);
    }
}