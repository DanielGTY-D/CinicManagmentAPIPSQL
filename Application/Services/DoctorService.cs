using Application.DTOs.Doctor;
using Application.DTOs.Speciality;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IUnitOfWork _uow;

    public DoctorService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<DoctorResponseDto>> GetAllDoctorsAsync()
    {
        var response = await _uow.Doctors.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<DoctorResponseDto> GetDoctorByIdAsync(int id)
    {
        var response = await _uow.Doctors.GetByIdAsync(id);

        if (response is null)
            throw new DllNotFoundException("Doctor not found");

        return MapToResponseDto(response);
    }

    public async Task<DoctorResponseDto> CreateDoctorAsync(DoctorRequestDto dto)
    {
        var request = new Doctor
        {
            LicenseNumber = dto.LicenseNumber.Trim(),
            EmployeeId = dto.EmployeeId,
            SpecialityId = dto.SpecialityId,
            ConsultingRoomId = dto.ConsultingRoomId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false,
        };

        await _uow.Doctors.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating doctor");

        return MapToResponseDto(request);
    }

    public async Task<DoctorResponseDto> UpdateDoctorAsync(int id, DoctorUpdateDto dto)
    {
        var doctor = await _uow.Doctors.GetByIdAsync(id);

        if (doctor is null)
            throw new NotFoundException("Doctor not found");

        doctor.LicenseNumber = dto.LicenseNumber;
        doctor.SpecialityId = dto.SpecialityId;
        doctor.ConsultingRoomId = dto.ConsultingRoomId;
        doctor.UpdatedAt = DateTime.UtcNow;

        await _uow.Doctors.UpdateAsync(doctor);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating doctor");

        return MapToResponseDto(doctor);
    }

    public async Task<DoctorResponseDto> DeleteDoctorAsync(int id)
    {
        var doctor = await _uow.Doctors.GetByIdAsync(id);

        if (doctor is null)
            throw new NotFoundException("Doctor not found");

        doctor.IsDeleted = true;

        await _uow.Doctors.UpdateAsync(doctor);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting doctor");

        return MapToResponseDto(doctor);
    }

    private DoctorResponseDto MapToResponseDto(Doctor d)
    {
        return new DoctorResponseDto
        {
            Id = d.Id,
            LicenseNumber = d.LicenseNumber,
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt,
            IsActive = d.IsActive,
            IsDeleted = d.IsDeleted,
            DesactivationReason = d.DesactivationReason,
            Speciality =
                d.Speciality == null
                    ? null!
                    : new SpecialityResponseDto
                    {
                        Id = d.Speciality.Id,
                        Name = d.Speciality.Name,
                        Description = d.Speciality.Description,
                        CreatedAt = d.Speciality.CreatedAt,
                        UpdatedAt = d.Speciality.UpdatedAt,
                    },
        };
    }
}
