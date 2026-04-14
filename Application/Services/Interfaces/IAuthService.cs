using Application.DTOs.Auth;
using Application.DTOs.User;

namespace Application.Services.Interfaces;

public interface IAuthService
{
    Task<string> LoginAsync(AuthLoginRequestDto dto);
    Task<UserResponseDto> RegisterAsync(UserRequestDto dto);
}