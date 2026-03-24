using System;

namespace Application.DTOs.Speciality;

public class SpecialityResponseDto : SimpleBaseResponseDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
