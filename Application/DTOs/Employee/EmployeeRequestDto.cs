using Application.DTOs.Doctor;
using Application.DTOs.Nomina;
using Domain.Enums;

namespace Application.DTOs.Employee;

public class EmployeeRequestDto
{
    public EmployeeType EmployeeType { get; set; }
    public int BaseSalary { get; set; }
    public DateTime HiredDate { get; set; }
    public int UserId { get; set; }
    public NominaRequestDto? Nomina { get; set; }
    public DoctorRequestDto? Doctor { get; set; }
}
