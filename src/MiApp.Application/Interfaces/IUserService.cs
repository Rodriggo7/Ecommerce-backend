using MiApp.Application.DTOs;

namespace MiApp.Application.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task DeleteUserAsync(Guid id);
}
