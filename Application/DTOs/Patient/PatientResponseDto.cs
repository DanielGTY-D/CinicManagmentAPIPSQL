using System;
using Application.DTOs.User;

namespace Application.DTOs.Patient;

public class PatientResponseDto : BaseResponseDto
{
    public string Curp { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string BloodGroup { get; set; } = string.Empty;
    public string Allergies { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = null!;
}
