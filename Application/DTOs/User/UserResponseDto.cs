using System;
using Application.DTOs.Role;

namespace Application.DTOs.User;

public class UserResponseDto : BaseResponseDto
{
    public string? Username { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsAssigned { get; set; }
    public RoleResponseDto? Role { get; set; } = null!;
}
