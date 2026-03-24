using System;

namespace Application.DTOs.Prescription;

public class PrescriptionUpdateDto
{
    public string Medicament { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
}
