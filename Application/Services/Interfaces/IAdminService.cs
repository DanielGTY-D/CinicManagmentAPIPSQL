using System;
using Application.DTOs.Admin;
using Application.DTOs.Appointment;

namespace Application.Services.Interfaces;

public interface IAdminService
{
    Task<IEnumerable<AdminResponseDto>> GetAllAdminsAsync();
    Task<AdminResponseDto> GetAdminByIdAsync(int id);
    Task<AdminResponseDto> CreateAdminAsync(AdminRequestDto dto);
    Task<AdminResponseDto> UpdateAdminAsync(int id, AdminUpdateDto dto);
    Task<AdminResponseDto> DeleteAdminAsync(int id);
}
