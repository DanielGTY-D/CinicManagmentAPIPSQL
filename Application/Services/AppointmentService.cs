using Application.DTOs.Appointment;
using Application.DTOs.Billing;
using Application.DTOs.ConsultingRoom;
using Application.DTOs.Diagnostic;
using Application.DTOs.Doctor;
using Application.DTOs.Patient;
using Application.DTOs.Role;
using Application.DTOs.Speciality;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _uow;

    public AppointmentService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetAllAppointmentsAsync()
    {
        var response = await _uow.Appointments.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<AppointmentResponseDto> GetAppointmentById(int id)
    {
        var response = await _uow.Appointments.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Appointment not found");

        return MapToResponseDto(response);
    }

    public async Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentRequestDto dto)
    {
        var request = new Appointment
        {
            Date = dto.Date,
            Status = dto.Status,
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            SpecialtyId = dto.SpecialtyId,
            ConsultingRoomId = dto.ConsultingRoomId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Appointments.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating appointment");

        return MapToResponseDto(request);
    }

    public async Task<AppointmentResponseDto> UpdateAppointmentAsync(int id, AppointmentUpdateDto dto)
    {
        var appointment = await _uow.Appointments.GetByIdAsync(id);

        if (appointment is null)
            throw new NotFoundException("Appointment not found");

        appointment.Date = dto.Date;
        appointment.Status = dto.Status;
        appointment.PatientId = dto.PatientId;
        appointment.DoctorId = dto.DoctorId;
        appointment.SpecialtyId = dto.SpecialtyId;
        appointment.ConsultingRoomId = dto.ConsultingRoomId;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _uow.Appointments.UpdateAsync(appointment);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating appointment");

        return MapToResponseDto(appointment);
    }

    public async Task<AppointmentResponseDto> DeleteAppointmentAsync(int id)
    {
        var appointment = await _uow.Appointments.GetByIdAsync(id);

        if (appointment is null)
            throw new NotFoundException("Appointment not found");

        await _uow.Appointments.RemoveAsync(appointment);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting appointment");

        return MapToResponseDto(appointment);
    }

    private AppointmentResponseDto MapToResponseDto(Appointment a)
    {
        return new AppointmentResponseDto
        {
            Id = a.Id,
            Date = a.Date,
            Status = a.Status,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt,
            Patient = a.Patient == null ? null! : new PatientResponseDto
            {
                Id = a.Patient.Id,
                Curp = a.Patient.Curp,
                BirthDate = a.Patient.BirthDate,
                BloodGroup = a.Patient.BloodGroup,
                Allergies = a.Patient.Allergies,
                IsActive = a.Patient.IsActive,
                IsDeleted = a.Patient.IsDeleted,
                CreatedAt = a.Patient.CreatedAt,
                User = a.Patient.User == null ? null! : new UserResponseDto
                {
                    Id = a.Patient.User.Id,
                    Email = a.Patient.User.Email,
                    FirstName = a.Patient.User.FirstName,
                    LastName = a.Patient.User.LastName,
                    Username = a.Patient.User.Username,
                    IsActive = a.Patient.User.IsActive,
                    IsDeleted = a.Patient.User.IsDeleted,
                    CreatedAt = a.Patient.User.CreatedAt,
                    Role = a.Patient.User.Role == null ? null! : new RoleResponseDto
                    {
                        Id = a.Patient.User.Role.Id,
                        Name = a.Patient.User.Role.Name,
                        IsActive = a.Patient.User.Role.IsActive
                    }
                }
            },
            Doctor = a.Doctor == null ? null! : new DoctorResponseDto
            {
                Id = a.Doctor.Id,
                LicenseNumber = a.Doctor.LicenseNumber,
                IsActive = a.Doctor.IsActive,
                IsDeleted = a.Doctor.IsDeleted,
                CreatedAt = a.Doctor.CreatedAt,
                Speciality = a.Doctor.Speciality == null ? null! : new SpecialityResponseDto
                {
                    Id = a.Doctor.Speciality.Id,
                    Name = a.Doctor.Speciality.Name,
                    Description = a.Doctor.Speciality.Description,
                    CreatedAt = a.Doctor.Speciality.CreatedAt
                }
            },
            Speciality = a.Specialty == null ? null! : new SpecialityResponseDto
            {
                Id = a.Specialty.Id,
                Name = a.Specialty.Name,
                Description = a.Specialty.Description,
                CreatedAt = a.Specialty.CreatedAt
            },
            ConsultingRoom = a.ConsultingRoom == null ? null! : new ConsultingRoomResponseDto
            {
                Id = a.ConsultingRoom.Id,
                RoomNumber = a.ConsultingRoom.RoomNumber,
                Floor = a.ConsultingRoom.Floor,
                IsAvailable = a.ConsultingRoom.IsAvailable,
                IsActive = a.ConsultingRoom.IsActive,
                IsDeleted = a.ConsultingRoom.IsDeleted,
                CreatedAt = a.ConsultingRoom.CreatedAt
            },
            Billing = a.Billing == null ? null : new BillingResponseDto
            {
                Id = a.Billing.Id,
                Amount = a.Billing.Amount,
                PaymentMethod = a.Billing.PaymentMethod,
                InvoiceNumber = a.Billing.InvoiceNumber,
                CreatedAt = a.Billing.CreatedAt
            },
            Diagnostic = a.Diagnostic == null ? null : new DiagnosticResponseDto
            {
                Id = a.Diagnostic.Id,
                Diagnosis = a.Diagnostic.Diagnosis,
                Treatment = a.Diagnostic.Treatment,
                CreatedAt = a.Diagnostic.CreatedAt
            }
        };
    }
}
