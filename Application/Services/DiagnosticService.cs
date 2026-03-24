using Application.DTOs.Diagnostic;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class DiagnosticService : IDiagnosticService
{
    private readonly IUnitOfWork _uow;

    public DiagnosticService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<DiagnosticResponseDto>> GetAllDiagnosticsAsync()
    {
        var response = await _uow.Diagnostics.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<DiagnosticResponseDto> GetDiagnosticByIdAsync(int id)
    {
        var response = await _uow.Diagnostics.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Diagnostic not found");

        return MapToResponseDto(response);
    }

    public async Task<DiagnosticResponseDto> CreateDiagnosticAsync(DiagnosticRequestDto dto)
    {
        var request = new Diagnostic
        {
            Diagnosis = dto.Diagnosis,
            Treatment = dto.Treatment,
            AppointmentId = dto.AppointmentId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Diagnostics.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating diagnostic");

        return MapToResponseDto(request);
    }

    public async Task<DiagnosticResponseDto> UpdateDiagnosticAsync(int id, DiagnosticUpdateDto dto)
    {
        var diagnostic = await _uow.Diagnostics.GetByIdAsync(id);

        if (diagnostic is null)
            throw new NotFoundException("Diagnostic not found");

        diagnostic.Diagnosis = dto.Diagnosis;
        diagnostic.Treatment = dto.Treatment;
        diagnostic.AppointmentId = dto.AppointmentId;
        diagnostic.UpdatedAt = DateTime.UtcNow;

        await _uow.Diagnostics.UpdateAsync(diagnostic);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating diagnostic");

        return MapToResponseDto(diagnostic);
    }

    public async Task<DiagnosticResponseDto> DeleteDiagnosticAsync(int id)
    {
        var diagnostic = await _uow.Diagnostics.GetByIdAsync(id);

        if (diagnostic is null)
            throw new NotFoundException("Diagnostic not found");

        await _uow.Diagnostics.RemoveAsync(diagnostic);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting diagnostic");

        return MapToResponseDto(diagnostic);
    }

    private DiagnosticResponseDto MapToResponseDto(Diagnostic d)
    {
        return new DiagnosticResponseDto
        {
            Id = d.Id,
            Diagnosis = d.Diagnosis,
            Treatment = d.Treatment,
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt
        };
    }
}
