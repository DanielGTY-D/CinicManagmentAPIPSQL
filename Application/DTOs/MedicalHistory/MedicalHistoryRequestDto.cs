using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.MedicalHistory;

public class MedicalHistoryRequestDto
{
    [Required(ErrorMessage = "El tipo es requerido")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El tipo debe tener entre 3 y 100 caracteres")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es requerida")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 1000 caracteres")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "El paciente es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un paciente válido")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "El doctor es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un doctor válido")]
    public int DoctorId { get; set; }
}
