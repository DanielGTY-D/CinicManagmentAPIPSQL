using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Role;

public class RoleRequestDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MinLength(1, ErrorMessage = "El nombre no puede estar vacio")]
    public string Name { get; set; } = string.Empty;
}
