using System;
using Application.DTOs.Diagnostic;

namespace Application.Services.Interfaces;

public interface IDiagnosticService
{
    Task<IEnumerable<DiagnosticResponseDto>> GetAllDiagnosticsAsync();
    Task<DiagnosticResponseDto> GetDiagnosticByIdAsync(int id);
    Task<DiagnosticResponseDto> CreateDiagnosticAsync(DiagnosticRequestDto dto);
    Task<DiagnosticResponseDto> UpdateDiagnosticAsync(int id, DiagnosticUpdateDto dto);
    Task<DiagnosticResponseDto> DeleteDiagnosticAsync(int id);
}
