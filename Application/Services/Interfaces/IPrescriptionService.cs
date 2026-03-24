using System;
using Application.DTOs.Prescription;
using Domain.Entities;

namespace Application.Services.Interfaces;

public interface IPrescriptionService 
{
    Task<IEnumerable<PrescriptionResponseDto>> GetAllPrescriptionsAsync();
    Task<PrescriptionResponseDto> GetPrescriptionByIdAsync(int id);
    Task<PrescriptionResponseDto> CreatePrescriptionAsync(PrescriptionRequestDto dto);
    Task<PrescriptionResponseDto> UpdatePrescriptionAsync(int id, PrescriptionUpdateDto dto);
    Task<PrescriptionResponseDto> DeletePrescriptionAsync(int id);
}
