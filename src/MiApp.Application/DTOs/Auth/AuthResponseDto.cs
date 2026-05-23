namespace MiApp.Application.DTOs.Auth;

public record AuthResponseDto(
    Guid UserId,
    string Email,
    string Name,
    string Token
);
