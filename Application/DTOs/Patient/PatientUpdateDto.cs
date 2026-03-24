using System;

namespace Application.DTOs.Patient;

public class PatientUpdateDto
{
    public string BloodGroup { get; set; } = string.Empty;
    public string Allergies { get; set; } = string.Empty;
}
