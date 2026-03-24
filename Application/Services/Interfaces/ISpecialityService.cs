using System;
using Application.DTOs.Speciality;
using Domain.Entities;

namespace Application.Services.Interfaces;

public interface ISpecialityService
{
    Task<IEnumerable<SpecialityResponseDto>> GetAllSpecialitiesAsync();
    Task<SpecialityResponseDto> GetSpecialityByIdAsync(int id);
    Task<SpecialityResponseDto> CreateSpecialityAsync(SpecialityRequestDto dto);
    Task<SpecialityResponseDto> UpdateSpecialityAsync(int id, SpecialityUpdateDto dto);
    Task<SpecialityResponseDto> DeleteSpecialityAsync(int id);
}
