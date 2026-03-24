using System;

namespace Application.DTOs.Speciality;

public class SpecialityRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
