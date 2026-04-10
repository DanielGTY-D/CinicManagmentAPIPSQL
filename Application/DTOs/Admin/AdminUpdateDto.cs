using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Admin;

public class AdminUpdateDto
{
    [Required(ErrorMessage = "El usuario es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un usuario válido")]
    public int UserId { get; set; }
}