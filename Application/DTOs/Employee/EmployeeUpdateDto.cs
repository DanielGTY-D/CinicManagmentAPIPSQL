using Domain.Enums;

namespace Application.DTOs.Employee;

public class EmployeeUpdateDto
{
    public EmployeeType EmployeeType { get; set; }
    public decimal BaseSalary { get; set; }
}
