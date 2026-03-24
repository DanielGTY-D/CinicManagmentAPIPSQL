using Application.DTOs.DoctorSchedule;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class DoctorScheduleService : IDoctorScheduleService
{
    private readonly IUnitOfWork _uow;

    public DoctorScheduleService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<DoctorScheduleResponseDto>> GetAllDoctorSchedulesAsync()
    {
        var response = await _uow.DoctorSchedules.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<DoctorScheduleResponseDto> GetDoctorScheduleByIdAsync(int id)
    {
        var response = await _uow.DoctorSchedules.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Doctor schedule not found");

        return MapToResponseDto(response);
    }

    public async Task<DoctorScheduleResponseDto> CreateDoctorScheduleAsync(DoctorScheduleRequestDto dto)
    {
        var request = new DoctorSchedule
        {
            DayOfWeek = dto.DayOfWeek,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            DoctorId = dto.DoctorId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.DoctorSchedules.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating doctor schedule");

        return MapToResponseDto(request);
    }

    public async Task<DoctorScheduleResponseDto> UpdateDoctorScheduleAsync(int id, DoctorScheduleUpdateDto dto)
    {
        var schedule = await _uow.DoctorSchedules.GetByIdAsync(id);

        if (schedule is null)
            throw new NotFoundException("Doctor schedule not found");

        schedule.DayOfWeek = dto.DayOfWeek;
        schedule.StartTime = dto.StartTime;
        schedule.EndTime = dto.EndTime;
        schedule.DoctorId = dto.DoctorId;
        schedule.UpdatedAt = DateTime.UtcNow;

        await _uow.DoctorSchedules.UpdateAsync(schedule);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating doctor schedule");

        return MapToResponseDto(schedule);
    }

    public async Task<DoctorScheduleResponseDto> DeleteDoctorScheduleAsync(int id)
    {
        var schedule = await _uow.DoctorSchedules.GetByIdAsync(id);

        if (schedule is null)
            throw new NotFoundException("Doctor schedule not found");

        await _uow.DoctorSchedules.RemoveAsync(schedule);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting doctor schedule");

        return MapToResponseDto(schedule);
    }

    private DoctorScheduleResponseDto MapToResponseDto(DoctorSchedule s)
    {
        return new DoctorScheduleResponseDto
        {
            Id = s.Id,
            DayOfWeek = s.DayOfWeek,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt
        };
    }
}
