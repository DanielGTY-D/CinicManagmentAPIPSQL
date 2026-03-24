namespace Domain.Entities;

public class MedicalHistory : SimpleBaseEntity
{
    public string Type { get; set; } =  string.Empty;
    public string Description { get; set; } = string.Empty;
    // fk
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
}
