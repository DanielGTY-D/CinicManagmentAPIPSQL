using Application.DTOs.Auth;

namespace Application.Services.Interfaces;

public interface IAuthService
{
    Task<string> LoginAsync(AuthLoginRequestDto dto);
}