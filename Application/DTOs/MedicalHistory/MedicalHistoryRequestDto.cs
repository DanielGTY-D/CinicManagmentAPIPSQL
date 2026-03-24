using System;

namespace Application.DTOs.MedicalHistory;

public class MedicalHistoryRequestDto
{
    public string Type { get; set; } =  string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
}
