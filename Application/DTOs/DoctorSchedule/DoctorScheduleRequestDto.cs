using System.ComponentModel.DataAnnotations;
using Application.Validations;

namespace Application.DTOs.DoctorSchedule;

public class DoctorScheduleRequestDto
{
    [Required(ErrorMessage = "El día de la semana es requerido")]
    [EnumDataType(typeof(DayOfWeek), ErrorMessage = "El día de la semana no es válido")]
    public DayOfWeek DayOfWeek { get; set; }

    [Required(ErrorMessage = "La hora de inicio es requerida")]
    public TimeSpan StartTime { get; set; }

    [Required(ErrorMessage = "La hora de fin es requerida")]
    [TimeGreaterThan("StartTime", ErrorMessage = "La hora de fin debe ser mayor a la hora de inicio")]
    public TimeSpan EndTime { get; set; }

    [Required(ErrorMessage = "El doctor es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un doctor válido")]
    public int DoctorId { get; set; }
}