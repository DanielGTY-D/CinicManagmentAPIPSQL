using System;

namespace Application.DTOs.Diagnostic;

public class DiagnosticUpdateDto
{
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public int AppointmentId { get; set; }
}
