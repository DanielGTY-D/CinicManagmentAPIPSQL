using Application.DTOs.MedicalHistory;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class MedicalHistoryService : IMedicalHistoryService
{
    private readonly IUnitOfWork _uow;

    public MedicalHistoryService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<MedicalHistoryResponseDto>> GetAllMedicalHistoriesAsync()
    {
        var response = await _uow.MedicalHistories.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<MedicalHistoryResponseDto> GetMedicalHistoryByIdAsync(int id)
    {
        var response = await _uow.MedicalHistories.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Medical history not found");

        return MapToResponseDto(response);
    }

    public async Task<MedicalHistoryResponseDto> CreateMedicalHistoryAsync(MedicalHistoryRequestDto dto)
    {
        var request = new MedicalHistory
        {
            Type = dto.Type,
            Description = dto.Description,
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.MedicalHistories.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating medical history");

        return MapToResponseDto(request);
    }

    public async Task<MedicalHistoryResponseDto> UpdateMedicalHistoryAsync(int id, MedicalHistoryUpdateDto dto)
    {
        var medicalHistory = await _uow.MedicalHistories.GetByIdAsync(id);

        if (medicalHistory is null)
            throw new NotFoundException("Medical history not found");

        medicalHistory.Type = dto.Type;
        medicalHistory.Description = dto.Description;
        medicalHistory.UpdatedAt = DateTime.UtcNow;

        await _uow.MedicalHistories.UpdateAsync(medicalHistory);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating medical history");

        return MapToResponseDto(medicalHistory);
    }

    public async Task<MedicalHistoryResponseDto> DeleteMedicalHistoryAsync(int id)
    {
        var medicalHistory = await _uow.MedicalHistories.GetByIdAsync(id);

        if (medicalHistory is null)
            throw new NotFoundException("Medical history not found");

        await _uow.MedicalHistories.RemoveAsync(medicalHistory);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting medical history");

        return MapToResponseDto(medicalHistory);
    }

    private MedicalHistoryResponseDto MapToResponseDto(MedicalHistory m)
    {
        return new MedicalHistoryResponseDto
        {
            Id = m.Id,
            Type = m.Type,
            Description = m.Description,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt
        };
    }
}
