using System;
using Application.DTOs.Patient;

namespace Application.Services.Interfaces;

public interface IPatientService
{
    Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync();
    Task<PatientResponseDto> GetPatientByIdAsync(int id);
    Task<PatientResponseDto> CreatePatientAsync(PatientRequestDto dto);
    Task<PatientResponseDto> UpdatePatientAsync(int id, PatientUpdateDto dto);
    Task<PatientResponseDto> DeletePatientAsync(int id);
}
