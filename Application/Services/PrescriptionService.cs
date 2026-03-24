using Application.DTOs.Prescription;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IUnitOfWork _uow;

    public PrescriptionService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<PrescriptionResponseDto>> GetAllPrescriptionsAsync()
    {
        var response = await _uow.Prescriptions.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<PrescriptionResponseDto> GetPrescriptionByIdAsync(int id)
    {
        var response = await _uow.Prescriptions.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Prescription not found");

        return MapToResponseDto(response);
    }

    public async Task<PrescriptionResponseDto> CreatePrescriptionAsync(PrescriptionRequestDto dto)
    {
        var request = new Prescription
        {
            Medicament = dto.Medicament,
            Dosage = dto.Dosage,
            Duration = dto.Duration,
            DiagnosticId = dto.DiagnosticId,
            MedicalHistoryId = dto.MedicalHistoryId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Prescriptions.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating prescription");

        return MapToResponseDto(request);
    }

    public async Task<PrescriptionResponseDto> UpdatePrescriptionAsync(int id, PrescriptionUpdateDto dto)
    {
        var prescription = await _uow.Prescriptions.GetByIdAsync(id);

        if (prescription is null)
            throw new NotFoundException("Prescription not found");

        prescription.Medicament = dto.Medicament;
        prescription.Frequency = dto.Frequency;
        prescription.Dosage = dto.Dosage;
        prescription.Duration = dto.Duration;
        prescription.UpdatedAt = DateTime.UtcNow;

        await _uow.Prescriptions.UpdateAsync(prescription);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating prescription");

        return MapToResponseDto(prescription);
    }

    public async Task<PrescriptionResponseDto> DeletePrescriptionAsync(int id)
    {
        var prescription = await _uow.Prescriptions.GetByIdAsync(id);

        if (prescription is null)
            throw new NotFoundException("Prescription not found");

        await _uow.Prescriptions.RemoveAsync(prescription);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting prescription");

        return MapToResponseDto(prescription);
    }

    private PrescriptionResponseDto MapToResponseDto(Prescription p)
    {
        return new PrescriptionResponseDto
        {
            Id = p.Id,
            Medicament = p.Medicament,
            Dosage = p.Dosage,
            Duration = p.Duration,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}
