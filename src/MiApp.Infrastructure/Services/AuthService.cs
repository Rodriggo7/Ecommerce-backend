using MiApp.Application.DTOs.Auth;
using MiApp.Application.Interfaces;
using MiApp.Application.Interfaces.Auth;
using MiApp.Application.Exceptions;
using MiApp.Application.Services;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;
using FluentValidation;

namespace MiApp.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        IValidator<RegisterRequestDto> registerValidator,
        IValidator<LoginRequestDto> loginValidator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var validationResult = await _registerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new MiApp.Application.Exceptions.ValidationException(validationResult.Errors);
        }

        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            throw new BadRequestException($"El correo electrónico {request.Email} ya está registrado.");
        }

        var passwordHash = _passwordHasher.Hash(request.Password);

        var user = new User(
            request.Email,
            request.Name,
            passwordHash
        );

        await _userRepository.AddAsync(user);

        var token = _jwtProvider.Generate(user);

        return new AuthResponseDto(
            user.Id,
            user.Email,
            user.Name,
            token
        );
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            throw new MiApp.Application.Exceptions.ValidationException(validationResult.Errors);
        }

        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new BadRequestException("Credenciales inválidas.");
        }

        var token = _jwtProvider.Generate(user);

        return new AuthResponseDto(
            user.Id,
            user.Email,
            user.Name,
            token
        );
    }
}
