using System;
using Application.DTOs.Doctor;
using Application.DTOs.Nomina;
using Application.DTOs.User;
using Domain.Enums;

namespace Application.DTOs.Employee;

public class EmployeeResponseDto : SimpleBaseResponseDto
{
    public EmployeeType EmployeeType { get; set; }
    public decimal BaseSalary { get; set; }
    public DateTime HiredDate { get; set; }
    public UserResponseDto User { get; set; } = null!;
    public IEnumerable<NominaResponseDto> Nominas { get; set; } = [];
    public DoctorResponseDto? Doctor { get; set; }
}
