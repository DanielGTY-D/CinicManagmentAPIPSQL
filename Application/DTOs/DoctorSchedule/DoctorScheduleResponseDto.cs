using System;

namespace Application.DTOs.DoctorSchedule;

public class DoctorScheduleResponseDto : SimpleBaseResponseDto
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}
