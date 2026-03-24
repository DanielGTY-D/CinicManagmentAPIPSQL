namespace Domain.Entities;

public class Prescription : SimpleBaseEntity
{
    public string Medicament  { get; set; } = string.Empty;
    public string Dosage  { get; set; } = string.Empty;
    public string Duration  { get; set; } = string.Empty;
    public string Frequency  { get; set; } = string.Empty;
    // fk
    public int DiagnosticId { get; set; }
    public Diagnostic Diagnostic { get; set; } = null!;
    // nav prop
    public int MedicalHistoryId { get; set; }
    public MedicalHistory MedicalHistory { get; set; } = null!;
}
