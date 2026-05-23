// Infrastructure/InfrastructureServiceExtensions.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiApp.Application.Interfaces;
using MiApp.Application.Interfaces.Auth;
using MiApp.Application.Services;
using MiApp.Infrastructure.Auth;
using MiApp.Infrastructure.Services;
using MiApp.Infrastructure.Persistence;
using MiApp.Infrastructure.Repositories;

namespace MiApp.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        // DbContext — Scoped: una instancia por request HTTP
        services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite( // cambiar a UseSqlServer en producción
        configuration.GetConnectionString("DefaultConnection")));
        // Repositorios — Scoped: una instancia por request HTTP
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Auth / Services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}