namespace Application.DTOs.Prescription;

public class PrescriptionResponseDto : SimpleBaseResponseDto
{
    public string Medicament  { get; set; } = string.Empty;
    public string Dosage  { get; set; } = string.Empty;
    public string Duration  { get; set; } = string.Empty;
}
