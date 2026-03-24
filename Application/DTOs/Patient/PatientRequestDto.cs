using System;

namespace Application.DTOs.Patient;

public class PatientRequestDto
{
    public string Curp { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string BloodGroup { get; set; } = string.Empty;
    public string Allergies { get; set; } = string.Empty;
    public int UserId { get; set; }
}
