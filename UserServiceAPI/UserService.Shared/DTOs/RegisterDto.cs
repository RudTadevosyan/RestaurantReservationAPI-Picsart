using System.Text.Json.Serialization;

namespace UserService.Shared.DTOs;

public record RegisterDto(
    string Email, 
    string Password, 
    string FullName, 
    string Role = "Client"
    );