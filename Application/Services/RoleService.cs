using Application.DTOs.Role;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class RoleService : IRoleService
{
    private readonly IUnitOfWork _uow;

    public RoleService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<RoleResponseDto>> GetAllRolesAsync()
    {
        var response = await _uow.Roles.GetAllAsync();

        return response.Select(MapToResponseDto); // comvierte cada elemento en un respnseDto
    }

    public async Task<RoleResponseDto> GetRoleByIdAsync(int id)
    {
        var response = await _uow.Roles.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Role not found");

        return MapToResponseDto(response);
    }

    public async Task<RoleResponseDto> CreateRoleAsync(RoleRequestDto dto)
    {
        var request = new Role
        {
            Name = dto.Name.Trim().ToLower(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false,
        };

        await _uow.Roles.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating role");

        return MapToResponseDto(request);
    }

    public async Task<RoleResponseDto> UpdateRoleAsync(int id, RoleUpdateDto dto)
    {
        var role = await _uow.Roles.GetByIdAsync(id);

        if (role is null)
            throw new NotFoundException("Role not found");

        role.Name = dto.Name.Trim().ToLower();
        role.UpdatedAt = DateTime.UtcNow;

        await _uow.Roles.UpdateAsync(role);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating role");

        return MapToResponseDto(role);
    }

    public async Task<RoleResponseDto> DeleteRoleAsync(int id)
    {
        var role = await _uow.Roles.GetByIdAsync(id);

        if (role is null)
            throw new NotFoundException("Role not found");

        role.IsDeleted = true;

        // await _uow.Roles.UpdateAsync(role); 
        await _uow.Roles.RemoveAsync(role);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting role");

        return MapToResponseDto(role);
    }

    private RoleResponseDto MapToResponseDto(Role r)
    {
        return new RoleResponseDto
        {
            Id = r.Id,
            Name = r.Name,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt,
            IsActive = r.IsActive,
            IsDeleted = r.IsDeleted,
            DesactivationReason = r.DesactivationReason,
        };
    }
}
