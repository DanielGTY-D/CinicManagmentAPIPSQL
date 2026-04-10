using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Patient;

public class PatientUpdateDto
{
    [Required(ErrorMessage = "El grupo sanguíneo es requerido")]
    [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "El grupo sanguíneo no es válido, debe ser A+, A-, B+, B-, AB+, AB-, O+ u O-")]
    public string BloodGroup { get; set; } = string.Empty;

    [Required(ErrorMessage = "Las alergias son requeridas")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Las alergias deben tener entre 3 y 500 caracteres")]
    public string Allergies { get; set; } = string.Empty;
}