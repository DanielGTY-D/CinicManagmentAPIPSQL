using System;

namespace Application.DTOs.insurance;

public class InsuranceResponseDto : SimpleBaseResponseDto
{
    public string Provider { get; set; } =  string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Coverage { get; set; } = string.Empty;
}
