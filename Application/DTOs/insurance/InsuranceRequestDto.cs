using System;

namespace Application.DTOs.insurance;

public class InsuranceRequestDto
{
    public string Provider { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Coverage { get; set; } = string.Empty;
    public int PatientId { get; set; }
}
