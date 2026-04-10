using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Patient;

public class PatientRequestDto
{
    [Required(ErrorMessage = "El CURP es requerido")]
    [StringLength(18, MinimumLength = 18, ErrorMessage = "El CURP debe tener exactamente 18 caracteres")]
    [RegularExpression(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$", ErrorMessage = "El CURP no tiene un formato válido")]
    public string Curp { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }

    [Required(ErrorMessage = "El grupo sanguíneo es requerido")]
    [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "El grupo sanguíneo no es válido, debe ser A+, A-, B+, B-, AB+, AB-, O+ u O-")]
    public string BloodGroup { get; set; } = string.Empty;

    [Required(ErrorMessage = "Las alergias son requeridas")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Las alergias deben tener entre 3 y 500 caracteres")]
    public string Allergies { get; set; } = string.Empty;

    [Required(ErrorMessage = "El usuario es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un usuario válido")]
    public int UserId { get; set; }
}