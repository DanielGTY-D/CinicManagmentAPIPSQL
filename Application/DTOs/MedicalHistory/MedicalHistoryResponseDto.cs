using System;

namespace Application.DTOs.MedicalHistory;

public class MedicalHistoryResponseDto : SimpleBaseResponseDto
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
