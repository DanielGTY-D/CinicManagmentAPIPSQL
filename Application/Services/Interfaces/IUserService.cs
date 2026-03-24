using Application.DTOs.User;

namespace Application.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto> GetUserByIdAsync(int id);
    Task<UserResponseDto> CreateUserAsync(UserRequestDto user);
    Task<UserResponseDto> UpdateUserAsync(int id, UserUpdateDto user);
    Task<UserResponseDto> DeleteUserAsync(int id, string DesactivationReason);
    Task<IEnumerable<UserResponseDto>> GetUnassignedUsersAsync();
}
