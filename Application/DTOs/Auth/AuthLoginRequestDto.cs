using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class AuthLoginRequestDto
{
    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato valido")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "El password es requerido")]
    public string Password { get; set; } = string.Empty;
}