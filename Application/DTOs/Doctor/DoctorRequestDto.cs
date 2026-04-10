using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Doctor;

public class DoctorRequestDto
{
    [Required(ErrorMessage = "El número de licencia es requerido")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "El número de licencia debe tener entre 5 y 20 caracteres")]
    [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "El número de licencia solo puede contener letras y números")]
    public string LicenseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "El empleado es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un empleado válido")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "La especialidad es requerida")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una especialidad válida")]
    public int SpecialityId { get; set; }

    [Required(ErrorMessage = "El consultorio es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un consultorio válido")]
    public int ConsultingRoomId { get; set; }
}