using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Prescription;

public class PrescriptionRequestDto
{
    [Required(ErrorMessage = "El medicamento es requerido")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El medicamento debe tener entre 3 y 100 caracteres")]
    public string Medicament { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dosis es requerida")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "La dosis debe tener entre 2 y 100 caracteres")]
    public string Dosage { get; set; } = string.Empty;

    [Required(ErrorMessage = "La duración es requerida")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La duración debe tener entre 2 y 50 caracteres")]
    public string Duration { get; set; } = string.Empty;

    [Required(ErrorMessage = "El diagnóstico es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un diagnóstico válido")]
    public int DiagnosticId { get; set; }
    
    [Required(ErrorMessage = "La frecuencia es requerida")]
    [Range(1, int.MaxValue, ErrorMessage = "La frecuencia no puede ir vacia")]
    public string Frequency  { get; set; } = string.Empty;

    [Required(ErrorMessage = "El historial médico es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un historial médico válido")]
    public int MedicalHistoryId { get; set; }
}