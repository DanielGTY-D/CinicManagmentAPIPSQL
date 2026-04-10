using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Employee;

public class EmployeeUpdateDto
{
    [Required(ErrorMessage = "El tipo de empleado es requerido")]
    [EnumDataType(typeof(EmployeeType), ErrorMessage = "El tipo de empleado no es válido")]
    public EmployeeType EmployeeType { get; set; }

    [Required(ErrorMessage = "El salario base es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El salario base debe ser mayor a 0")]
    public decimal BaseSalary { get; set; }
}