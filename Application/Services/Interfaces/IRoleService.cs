using System;
using Application.DTOs.Role;
using Domain.Entities;

namespace Application.Services.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleResponseDto>> GetAllRolesAsync();
    Task<RoleResponseDto> GetRoleByIdAsync(int id);
    Task<RoleResponseDto> CreateRoleAsync(RoleRequestDto dto);
    Task<RoleResponseDto> UpdateRoleAsync(int id, RoleUpdateDto dto);
    Task<RoleResponseDto> DeleteRoleAsync(int id);
}
