using System;
using Application.DTOs.Speciality;

namespace Application.DTOs.Doctor;

public class DoctorResponseDto : BaseResponseDto
{
    public string LicenseNumber { get; set; } = string.Empty;
    public SpecialityResponseDto Speciality { get; set; } = null!;
}
