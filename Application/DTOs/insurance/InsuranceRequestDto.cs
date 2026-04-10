using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.insurance;

public class InsuranceRequestDto
{
    [Required(ErrorMessage = "El proveedor es requerido")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El proveedor debe tener entre 3 y 100 caracteres")]
    public string Provider { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de póliza es requerido")]
    [StringLength(50, MinimumLength = 5, ErrorMessage = "El número de póliza debe tener entre 5 y 50 caracteres")]
    [RegularExpression(@"^[a-zA-Z0-9\-]+$", ErrorMessage = "El número de póliza solo puede contener letras, números y guiones")]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de expiración es requerida")]
    [DataType(DataType.Date)]
    public DateTime ExpiresAt { get; set; }

    [Required(ErrorMessage = "La cobertura es requerida")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "La cobertura debe tener entre 10 y 500 caracteres")]
    public string Coverage { get; set; } = string.Empty;

    [Required(ErrorMessage = "El paciente es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un paciente válido")]
    public int PatientId { get; set; }
}