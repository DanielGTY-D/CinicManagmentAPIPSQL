namespace Domain.Entities;

public class DoctorSchedule : SimpleBaseEntity
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
}
