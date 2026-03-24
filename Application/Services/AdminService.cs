using Application.DTOs.Admin;
using Application.DTOs.Role;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AdminService : IAdminService
{
    private readonly IUnitOfWork _uow;

    public AdminService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<AdminResponseDto>> GetAllAdminsAsync()
    {
        var response = await _uow.Admins.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<AdminResponseDto> GetAdminByIdAsync(int id)
    {
        var response = await _uow.Admins.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Admin not found");

        return MapToResponseDto(response);
    }

    public async Task<AdminResponseDto> CreateAdminAsync(AdminRequestDto dto)
    {
        var request = new Admin
        {
            UserId = dto.UserId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };

        await _uow.Admins.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating admin");

        return MapToResponseDto(request);
    }

    public async Task<AdminResponseDto> UpdateAdminAsync(int id, AdminUpdateDto dto)
    {
        var admin = await _uow.Admins.GetByIdAsync(id);

        if (admin is null)
            throw new NotFoundException("Admin not found");

        admin.UserId = dto.UserId;
        admin.UpdatedAt = DateTime.UtcNow;

        await _uow.Admins.UpdateAsync(admin);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating admin");

        return MapToResponseDto(admin);
    }

    public async Task<AdminResponseDto> DeleteAdminAsync(int id)
    {
        var admin = await _uow.Admins.GetByIdAsync(id);

        if (admin is null)
            throw new NotFoundException("Admin not found");

        await _uow.Admins.RemoveAsync(admin);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting admin");

        return MapToResponseDto(admin);
    }

    private AdminResponseDto MapToResponseDto(Admin a)
    {
        return new AdminResponseDto
        {
            Id = a.Id,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt,
            IsActive = a.IsActive,
            IsDeleted = a.IsDeleted,
            DesactivationReason = a.DesactivationReason,
            User = new UserResponseDto
            {
                Id = a.User.Id,
                Email = a.User.Email,
                FirstName = a.User.FirstName,
                LastName = a.User.LastName,
                Username = a.User.Username,
                Role = new RoleResponseDto
                {
                    Id = a.User.RoleId,
                    Name = a.User.Role.Name,
                    IsActive = a.User.Role.IsActive,
                },
                IsActive = a.User.IsActive,
                IsDeleted = a.User.IsDeleted,
                DesactivationReason = a.User.DesactivationReason,
                CreatedAt = a.User.CreatedAt,
                UpdatedAt = a.User.UpdatedAt
            }
        };
    }
}
