using System;
using Application.DTOs.MedicalHistory;

namespace Application.Services.Interfaces;

public interface IMedicalHistoryService
{
    Task<IEnumerable<MedicalHistoryResponseDto>> GetAllMedicalHistoriesAsync();
    Task<MedicalHistoryResponseDto> GetMedicalHistoryByIdAsync(int id);
    Task<MedicalHistoryResponseDto> CreateMedicalHistoryAsync(MedicalHistoryRequestDto dto);
    Task<MedicalHistoryResponseDto> UpdateMedicalHistoryAsync(int id, MedicalHistoryUpdateDto dto);
    Task<MedicalHistoryResponseDto> DeleteMedicalHistoryAsync(int id);
}
