using Application.DTOs.Employee;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    [Authorize(Roles = "admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetAllEmployees()
    {
        return Ok(await _service.GetAllEmployeesAsync());
    }

    [Authorize(Roles = "admin")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeById(int id)
    {
        return Ok(await _service.GetEmployeeByIdAsync(id));
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<ActionResult<EmployeeResponseDto>> CreateEmployee( [FromBody] EmployeeRequestDto dto)
    {
        var result = await _service.CreateEmployeeAsync(dto);
        return Created($"employees/{result.Id}", result);
    }

    [Authorize(Roles = "admin")]     
    [HttpPut("{id:int}")]
    public async Task<ActionResult<EmployeeResponseDto>> UpdateEmployee(
        int id,
        [FromBody] EmployeeUpdateDto dto
    )
    {
        return Ok(await _service.UpdateEmployeeAsync(id, dto));
    }

    [Authorize(Roles = "admin")]    
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<EmployeeResponseDto>> DeleteEmployee(int id)
    {
        return Ok(await _service.DeleteEmployeeAsync(id));
    }
}
