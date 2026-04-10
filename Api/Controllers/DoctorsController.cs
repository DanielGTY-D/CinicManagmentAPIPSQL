using Application.DTOs.Doctor;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _service;

    public DoctorsController(IDoctorService service)
    {
        _service = service;
    }

    [Authorize(Roles = "admin, patient, doctor")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorResponseDto>>> GetAllDoctors()
    {
        return Ok(await _service.GetAllDoctorsAsync());
    }

    [Authorize(Roles = "admin, patient, doctor")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> GetDoctorById(int id)
    {
        return Ok(await _service.GetDoctorByIdAsync(id));
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<ActionResult<DoctorResponseDto>> CreateDoctor( [FromBody] DoctorRequestDto dto)
    {
        return Ok(await _service.CreateDoctorAsync(dto));
    }

    [Authorize(Roles = "admin")]    
    [HttpPut("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> UpdateDoctor(int id, [FromBody] DoctorUpdateDto dto)
    {
        return Ok(await _service.UpdateDoctorAsync(id, dto));
    }
    
    [Authorize(Roles = "admin")]   
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> DeleteDoctor(int id)
    {
        return Ok(await _service.DeleteDoctorAsync(id));
    } 
}

