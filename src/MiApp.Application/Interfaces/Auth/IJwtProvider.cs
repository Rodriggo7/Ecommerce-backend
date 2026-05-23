using MiApp.Domain.Entities;

namespace MiApp.Application.Interfaces.Auth;

public interface IJwtProvider
{
    string Generate(User user);
}
