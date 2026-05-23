namespace MiApp.Application.DTOs.Auth;

public record RegisterRequestDto(
    string Email,
    string Name,
    string Password
);
