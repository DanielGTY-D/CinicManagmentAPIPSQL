using Application.DTOs.insurance;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class InsuranceService : IInsuranceService
{
    private readonly IUnitOfWork _uow;

    public InsuranceService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<InsuranceResponseDto>> GetAllInsurancesAsync()
    {
        var response = await _uow.Insurances.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<InsuranceResponseDto> GetInsuranceByIdAsync(int id)
    {
        var response = await _uow.Insurances.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Insurance not found");

        return MapToResponseDto(response);
    }

    public async Task<InsuranceResponseDto> CreateInsuranceAsync(InsuranceRequestDto dto)
    {
        var request = new Insurance
        {
            Provider = dto.Provider,
            PolicyNumber = dto.PolicyNumber,
            ExpiresAt = dto.ExpiresAt,
            Coverage = dto.Coverage,
            PatientId = dto.PatientId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Insurances.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating insurance");

        return MapToResponseDto(request);
    }

    public async Task<InsuranceResponseDto> UpdateInsuranceAsync(int id, InsuranceUpdateDto dto)
    {
        var insurance = await _uow.Insurances.GetByIdAsync(id);

        if (insurance is null)
            throw new NotFoundException("Insurance not found");

        insurance.Provider = dto.Provider;
        insurance.PolicyNumber = dto.PolicyNumber;
        insurance.ExpiresAt = dto.ExpiresAt;
        insurance.Coverage = dto.Coverage;
        insurance.UpdatedAt = DateTime.UtcNow;

        await _uow.Insurances.UpdateAsync(insurance);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating insurance");

        return MapToResponseDto(insurance);
    }

    public async Task<InsuranceResponseDto> DeleteInsuranceAsync(int id)
    {
        var insurance = await _uow.Insurances.GetByIdAsync(id);

        if (insurance is null)
            throw new NotFoundException("Insurance not found");

        await _uow.Insurances.RemoveAsync(insurance);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting insurance");

        return MapToResponseDto(insurance);
    }

    private InsuranceResponseDto MapToResponseDto(Insurance i)
    {
        return new InsuranceResponseDto
        {
            Id = i.Id,
            Provider = i.Provider,
            PolicyNumber = i.PolicyNumber,
            ExpiresAt = i.ExpiresAt,
            Coverage = i.Coverage,
            CreatedAt = i.CreatedAt,
            UpdatedAt = i.UpdatedAt
        };
    }
}
