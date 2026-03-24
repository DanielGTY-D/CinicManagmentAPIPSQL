using System;
using Application.DTOs.Doctor;
using Domain.Entities;

namespace Application.Services.Interfaces;

public interface IDoctorService
{
    Task<IEnumerable<DoctorResponseDto>> GetAllDoctorsAsync();
    Task<DoctorResponseDto> GetDoctorByIdAsync(int id);
    Task<DoctorResponseDto> CreateDoctorAsync(DoctorRequestDto dto);
    Task<DoctorResponseDto> UpdateDoctorAsync(int id, DoctorUpdateDto dto);
    Task<DoctorResponseDto> DeleteDoctorAsync(int id);
}
