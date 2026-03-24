using System;
using Application.DTOs.Appointment;

namespace Application.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentResponseDto>> GetAllAppointmentsAsync();
    Task<AppointmentResponseDto> GetAppointmentById(int id);
    Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentRequestDto dto);
    Task<AppointmentResponseDto> UpdateAppointmentAsync(int id, AppointmentUpdateDto dto);
    Task<AppointmentResponseDto> DeleteAppointmentAsync(int id);
}
