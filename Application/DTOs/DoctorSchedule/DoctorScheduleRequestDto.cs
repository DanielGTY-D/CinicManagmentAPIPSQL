using System;

namespace Application.DTOs.DoctorSchedule;

public class DoctorScheduleRequestDto
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int DoctorId { get; set; }
}
