using Application.DTOs.Employee;

namespace Application.Services.Interfaces;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync();
    Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id);
    Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto dto);
    Task<EmployeeResponseDto> UpdateEmployeeAsync(int id, EmployeeUpdateDto dto);
    Task<EmployeeResponseDto> DeleteEmployeeAsync(int id);
}
