using MiApp.Application.DTOs;
using MiApp.Application.Interfaces;
using MiApp.Application.Services;
using MiApp.Domain.Exceptions;

namespace MiApp.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users.Select(u => new UserDto(
            u.Id,
            u.Email,
            u.Name,
            u.Role,
            u.CreatedAt
        ));
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException($"El usuario con ID {id} no fue encontrado.");

        await _userRepository.DeleteAsync(user.Id);
    }
}
