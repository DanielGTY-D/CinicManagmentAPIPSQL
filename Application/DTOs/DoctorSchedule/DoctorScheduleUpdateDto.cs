using System;

namespace Application.DTOs.DoctorSchedule;

public class DoctorScheduleUpdateDto
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    // fk
    public int DoctorId { get; set; }
}
