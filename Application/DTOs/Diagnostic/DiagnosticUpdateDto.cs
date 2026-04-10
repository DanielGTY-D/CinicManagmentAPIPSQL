using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Diagnostic;

public class DiagnosticUpdateDto
{
    [Required(ErrorMessage = "El diagnóstico es requerido")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "El diagnóstico debe tener entre 10 y 500 caracteres")]
    public string Diagnosis { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tratamiento es requerido")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "El tratamiento debe tener entre 10 y 500 caracteres")]
    public string Treatment { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cita es requerida")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una cita válida")]
    public int AppointmentId { get; set; }
}