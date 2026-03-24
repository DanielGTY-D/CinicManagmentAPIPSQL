using Application.DTOs.Patient;
using Application.DTOs.Role;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class PatientService : IPatientService
{
    private readonly IUnitOfWork _uow;

    public PatientService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<PatientResponseDto>> GetAllPatientsAsync()
    {
        var response = await _uow.Patients.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<PatientResponseDto> GetPatientByIdAsync(int id)
    {
        var response = await _uow.Patients.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Patient not found");

        return MapToResponseDto(response);
    }

    public async Task<PatientResponseDto> CreatePatientAsync(PatientRequestDto dto)
    {
        var request = new Patient
        {
            Curp = dto.Curp,
            BirthDate = dto.BirthDate,
            BloodGroup = dto.BloodGroup,
            Allergies = dto.Allergies,
            UserId = dto.UserId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };

        await _uow.Patients.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating patient");

        return MapToResponseDto(request);
    }

    public async Task<PatientResponseDto> UpdatePatientAsync(int id, PatientUpdateDto dto)
    {
        var patient = await _uow.Patients.GetByIdAsync(id);

        if (patient is null)
            throw new NotFoundException("Patient not found");
        
        patient.BloodGroup = dto.BloodGroup;
        patient.Allergies = dto.Allergies;
        patient.UpdatedAt = DateTime.UtcNow;

        await _uow.Patients.UpdateAsync(patient);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating patient");

        return MapToResponseDto(patient);
    }

    public async Task<PatientResponseDto> DeletePatientAsync(int id)
    {
        var patient = await _uow.Patients.GetByIdAsync(id);

        if (patient is null)
            throw new NotFoundException("Patient not found");

        await _uow.Patients.RemoveAsync(patient);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting patient");

        return MapToResponseDto(patient);
    }

    private PatientResponseDto MapToResponseDto(Patient p)
    {
        return new PatientResponseDto
        {
            Id = p.Id,
            Curp = p.Curp,
            BirthDate = p.BirthDate,
            BloodGroup = p.BloodGroup,
            Allergies = p.Allergies,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsActive = p.IsActive,
            IsDeleted = p.IsDeleted,
            DesactivationReason = p.DesactivationReason,
            User = p.User == null ? null! : new UserResponseDto
            {
                Id = p.User.Id,
                Email = p.User.Email,
                FirstName = p.User.FirstName,
                LastName = p.User.LastName,
                Username = p.User.Username,
                IsActive = p.User.IsActive,
                IsDeleted = p.User.IsDeleted,
                CreatedAt = p.User.CreatedAt,
                Role = p.User.Role == null ? null! : new RoleResponseDto
                {
                    Id = p.User.Role.Id,
                    Name = p.User.Role.Name,
                    IsActive = p.User.Role.IsActive
                }
            }
        };
    }
}
