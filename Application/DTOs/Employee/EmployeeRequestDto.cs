using System.ComponentModel.DataAnnotations;
using Application.DTOs.Doctor;
using Application.DTOs.Nomina;
using Domain.Enums;

namespace Application.DTOs.Employee;

public class EmployeeRequestDto
{
    [Required(ErrorMessage = "El tipo de empleado es requerido")]
    [EnumDataType(typeof(EmployeeType), ErrorMessage = "El tipo de empleado no es válido")]
    public EmployeeType EmployeeType { get; set; }

    [Required(ErrorMessage = "El salario base es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El salario base debe ser mayor a 0")]
    public decimal BaseSalary { get; set; }

    [Required(ErrorMessage = "La fecha de contratación es requerida")]
    [DataType(DataType.Date)]
    public DateTime HiredDate { get; set; }

    [Required(ErrorMessage = "El usuario es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un usuario válido")]
    public int UserId { get; set; }

    public NominaRequestDto? Nomina { get; set; }
    public DoctorRequestDto? Doctor { get; set; }
}