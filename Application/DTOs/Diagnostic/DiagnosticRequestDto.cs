using System;

namespace Application.DTOs.Diagnostic;

public class DiagnosticRequestDto
{
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public int AppointmentId { get; set; }
}
