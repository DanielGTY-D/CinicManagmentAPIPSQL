using Application.DTOs.Role;
using Application.DTOs.User;
using Application.Services.Interfaces;
using Application.Exceptions;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;

    public UserService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var response = await _uow.Users.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<UserResponseDto> GetUserByIdAsync(int id)
    {
        var user = await _uow.Users.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("User not found");

        return MapToResponseDto(user);
    }

    public async Task<UserResponseDto> CreateUserAsync(UserRequestDto dto)
    {
        var request = new User
        {
            Email = dto.Email,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Username = $"{dto.FirstName.Trim()} {dto.LastName.Trim()}",
            RoleId = 2, // TODO: Esto esta hardcodeado, hace falta eliminar y volver a crear la base de datos
            PasswordHash = dto.PasswordHash.Trim(),
            IsActive = true,
            IsAssigned = false,
            DesactivationReason = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null,
            ProfileImage = null,
        };

        await _uow.Users.AddAsync(request);

        int result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating user");

        return MapToResponseDto(request);
    }

    public async Task<UserResponseDto> UpdateUserAsync(int id, UserUpdateDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("User not found");

        user.Username = dto.Username;
        user.Email = dto.Email;
        user.LastName = dto.LastName;
        user.FirstName = dto.FirstName;
        user.UpdatedAt = DateTime.Today;
        user.RoleId = dto.RoleId;
        user.ProfileImage = dto.ProfileImage;

        await _uow.Users.UpdateAsync(user);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating user");

        return MapToResponseDto(user);
    }

    public async Task<UserResponseDto> DeleteUserAsync(int id, string DesactivationReason)
    {
        var user = await _uow.Users.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("User not found");

        user.IsActive = true;
        user.DesactivationReason = DesactivationReason;

        await _uow.Users.UpdateAsync(user);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new("Couldn't remove user");

        return MapToResponseDto(user);
    }
    
    //
    public async Task<IEnumerable<UserResponseDto>> GetUnassignedUsersAsync()
    {
        var response = await _uow.Users.FindUnassignedAsync();
        return response.Select(MapToResponseDto);
    }

    private UserResponseDto MapToResponseDto(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Username = user.Username,
            Role = user.Role != null ?  new RoleResponseDto
            {
                Id = user.RoleId,
                Name = user.Role.Name,
                IsActive = user.Role.IsActive,
            } : null,
            IsActive = user.IsActive,
            DesactivationReason = user.DesactivationReason,
            CreatedAt = user.CreatedAt,
        };
    }
}
