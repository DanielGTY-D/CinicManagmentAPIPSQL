using Application.DTOs.Auth;
using Application.DTOs.Token;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Interfaces;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _uow = unitOfWork;
        _tokenService = tokenService;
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
}