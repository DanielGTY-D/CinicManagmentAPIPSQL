using System;

namespace Application.DTOs.Doctor;

public class DoctorUpdateDto
{
    public string LicenseNumber { get; set; } = string.Empty;
    public int SpecialityId { get; set; }
    public int ConsultingRoomId { get; set; }
}
