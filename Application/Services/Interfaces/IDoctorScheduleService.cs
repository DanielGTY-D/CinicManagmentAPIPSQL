using System;
using Application.DTOs.DoctorSchedule;

namespace Application.Services.Interfaces;

public interface IDoctorScheduleService
{
    Task<IEnumerable<DoctorScheduleResponseDto>> GetAllDoctorSchedulesAsync();
    Task<DoctorScheduleResponseDto> GetDoctorScheduleByIdAsync(int id);
    Task<DoctorScheduleResponseDto> CreateDoctorScheduleAsync(DoctorScheduleRequestDto dto);
    Task<DoctorScheduleResponseDto> UpdateDoctorScheduleAsync(int id, DoctorScheduleUpdateDto dto);
    Task<DoctorScheduleResponseDto> DeleteDoctorScheduleAsync(int id);
}
