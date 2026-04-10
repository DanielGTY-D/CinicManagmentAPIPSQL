using Application.DTOs.Speciality;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class SpecialityService : ISpecialityService
{
    private readonly IUnitOfWork _uow;

    public SpecialityService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<SpecialityResponseDto>> GetAllSpecialitiesAsync()
    {
        var response = await _uow.Specialities.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<SpecialityResponseDto> GetSpecialityByIdAsync(int id)
    {
        var response = await _uow.Specialities.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Speciality not found");

        return MapToResponseDto(response);
    }

    public async Task<SpecialityResponseDto> CreateSpecialityAsync( SpecialityRequestDto dto)
    {
        var request = new Speciality
        {
            Name = dto.Name.Trim().ToLower(),
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Specialities.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating speciality");

        return MapToResponseDto(request);       
    }

    public async Task<SpecialityResponseDto> UpdateSpecialityAsync(int id, SpecialityUpdateDto dto)
    {
        var speciality = await _uow.Specialities.GetByIdAsync(id);

        if (speciality is null)
            throw new NotFoundException("Speciality not found");

        speciality.Name = dto.Name.Trim().ToLower();
        speciality.Description = dto.Description;
        speciality.UpdatedAt = DateTime.UtcNow;

        await _uow.Specialities.UpdateAsync(speciality);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating speciality");

        return MapToResponseDto(speciality);
    }

    public async Task<SpecialityResponseDto> DeleteSpecialityAsync(int id)
    {
        var speciality = await _uow.Specialities.GetByIdAsync(id);

        if (speciality is null)
            throw new NotFoundException("Speciality not found");
        
        await _uow.Specialities.RemoveAsync(speciality);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting speciality");

        return MapToResponseDto(speciality);
    }

    private SpecialityResponseDto MapToResponseDto(Speciality s)
    {
        return new SpecialityResponseDto
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt
        };
    }
}
