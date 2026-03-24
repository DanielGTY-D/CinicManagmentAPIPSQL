using System;

namespace Application.DTOs.Diagnostic;

public class DiagnosticResponseDto : SimpleBaseResponseDto
{
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
}
