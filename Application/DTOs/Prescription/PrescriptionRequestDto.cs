using System;

namespace Application.DTOs.Prescription;

public class PrescriptionRequestDto
{
    public string Medicament { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public int DiagnosticId { get; set; }
    public int MedicalHistoryId { get; set; }
}
