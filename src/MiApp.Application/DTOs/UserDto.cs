namespace MiApp.Application.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    string Name,
    string Role,
    DateTime CreatedAt
);
