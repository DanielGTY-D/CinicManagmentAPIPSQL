using System;

namespace Application.DTOs.Doctor;

public class DoctorRequestDto
{
    public string LicenseNumber { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public int SpecialityId { get; set; }
    public int ConsultingRoomId { get; set; }
}
