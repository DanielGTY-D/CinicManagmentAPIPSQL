using Application.DTOs.Auth;
using Application.DTOs.Token;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Interfaces;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly IUserService _userService;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService, IUserService userService)
    {
        _uow = unitOfWork;
        _tokenService = tokenService;
        _userService = userService;
    }

    public async Task<string> LoginAsync(AuthLoginRequestDto dto)
    {
        var user = await _uow.Users.FindByEmailAsync(dto.Email);

        if (user is null)
            throw new UnauthorizedException("Invalid credentials: Email");
        
        if ( user.PasswordHash != dto.Password) 
            throw new UnauthorizedException("Invalid credentials: Password");

        if (!user.IsActive)
            throw new ForbiddenException("User is inactive");

        var tokenDto = new TokenDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.Name,
        };

        var token = _tokenService.GenerateToken(tokenDto);

        return token;
    }

    public async Task<UserResponseDto> RegisterAsync(UserRequestDto dto)
    {
        var userExists = await _uow.Users.FindByEmailAsync(dto.Email);

        if (userExists is not null)
            throw new ConflictException("User already exists");

        return await _userService.CreateUserAsync(dto);
    }
}