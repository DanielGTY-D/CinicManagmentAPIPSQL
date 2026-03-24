using System;
using Application.DTOs.insurance;

namespace Application.Services.Interfaces;

public interface IInsuranceService
{
    Task<IEnumerable<InsuranceResponseDto>> GetAllInsurancesAsync();
    Task<InsuranceResponseDto> GetInsuranceByIdAsync(int id);
    Task<InsuranceResponseDto> CreateInsuranceAsync(InsuranceRequestDto dto);
    Task<InsuranceResponseDto> UpdateInsuranceAsync(int id, InsuranceUpdateDto dto);
    Task<InsuranceResponseDto> DeleteInsuranceAsync(int id);
}
