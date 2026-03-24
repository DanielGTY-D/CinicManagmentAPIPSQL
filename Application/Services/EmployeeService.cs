using Application.DTOs.Doctor;
using Application.DTOs.Employee;
using Application.DTOs.Nomina;
using Application.DTOs.Role;
using Application.DTOs.Speciality;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork _uow;

    public EmployeeService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync()
    {
        var response = await _uow.Employees.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id)
    {
        var response = await _uow.Employees.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Employee not found");

        return MapToResponseDto(response);
    }

    public async Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto dto)
    {
        var request = new Employee
        {
            EmployeeType = dto.EmployeeType,
            BaseSalary = dto.BaseSalary,
            HiredDate = dto.HiredDate,
            UserId = dto.UserId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false,
            Nominas = dto.Nomina is not null
                ? new List<Nomina>
                {
                    new Nomina
                    {
                        Amount = dto.Nomina.Amount,
                        PaymentDate = dto.Nomina.PaymentDate,
                        PaymentStatus = PaymentStatus.Due,
                        CreatedAt = DateTime.UtcNow,
                    }
                }
                : [],
        };

        if (request.EmployeeType == EmployeeType.Doctor)
        {
            request.Doctor = new Doctor
            {
                CreatedAt = DateTime.Today,
                LicenseNumber = dto.Doctor!.LicenseNumber,
                SpecialityId = dto.Doctor.SpecialityId,
                ConsultingRoomId = dto.Doctor.ConsultingRoomId,
                IsActive = true,
                IsDeleted = false,
            };
        }

        await _uow.Employees.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating employee");

        return MapToResponseDto(request);
    }

    public async Task<EmployeeResponseDto> UpdateEmployeeAsync(int id, EmployeeUpdateDto dto)
    {
        var employee = await _uow.Employees.GetByIdAsync(id);

        if (employee is null)
            throw new NotFoundException("Employee not found");

        employee.EmployeeType = dto.EmployeeType;
        employee.BaseSalary = dto.BaseSalary;
        employee.UpdatedAt = DateTime.UtcNow;

        await _uow.Employees.UpdateAsync(employee);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating employee");

        return MapToResponseDto(employee);
    }

    public async Task<EmployeeResponseDto> DeleteEmployeeAsync(int id)
    {
        var employee = await _uow.Employees.GetByIdAsync(id);

        if (employee is null)
            throw new NotFoundException("Employee not found");

        employee.IsDeleted = true;

        await _uow.Employees.UpdateAsync(employee);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting employee");

        return MapToResponseDto(employee);
    }

    private EmployeeResponseDto MapToResponseDto(Employee e)
    {
        return new EmployeeResponseDto
        {
            Id = e.Id,
            EmployeeType = e.EmployeeType,
            BaseSalary = e.BaseSalary,
            HiredDate = e.HiredDate,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
            User =
                e.User == null
                    ? null!
                    : new UserResponseDto
                    {
                        Id = e.User.Id,
                        Email = e.User.Email,
                        FirstName = e.User.FirstName,
                        LastName = e.User.LastName,
                        Username = e.User.Username,
                        IsActive = e.User.IsActive,
                        IsDeleted = e.User.IsDeleted,
                        CreatedAt = e.User.CreatedAt,
                        Role =
                            e.User.Role == null
                                ? null!
                                : new RoleResponseDto
                                {
                                    Id = e.User.Role.Id,
                                    Name = e.User.Role.Name,
                                    IsActive = e.User.Role.IsActive,
                                },
                    },
            Nominas = e.Nominas.Select(n => new NominaResponseDto
            {
                Id = n.Id,
                PaymentDate = n.PaymentDate,
                Amount = n.Amount,
                PaymentStatus = n.PaymentStatus,
                CreatedAt = n.CreatedAt,
                UpdatedAt = n.UpdatedAt,
            }),
            Doctor =
                e.Doctor == null
                    ? null
                    : new DoctorResponseDto
                    {
                        Id = e.Doctor.Id,
                        LicenseNumber = e.Doctor.LicenseNumber,
                        CreatedAt = e.Doctor.CreatedAt,
                        UpdatedAt = e.Doctor.UpdatedAt,
                        IsActive = e.Doctor.IsActive,
                        IsDeleted = e.Doctor.IsDeleted,
                        Speciality =
                            e.Doctor.Speciality == null
                                ? null!
                                : new SpecialityResponseDto
                                {
                                    Id = e.Doctor.Speciality.Id,
                                    Name = e.Doctor.Speciality.Name,
                                    Description = e.Doctor.Speciality.Description,
                                    CreatedAt = e.Doctor.Speciality.CreatedAt,
                                    UpdatedAt = e.Doctor.Speciality.UpdatedAt,
                                },
                    },
        };
    }
}