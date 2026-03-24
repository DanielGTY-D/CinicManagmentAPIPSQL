namespace Domain.Entities;

public class Insurance : SimpleBaseEntity
{
    public string Provider { get; set; } =  string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Coverage { get; set; } = string.Empty;
    //
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
}
