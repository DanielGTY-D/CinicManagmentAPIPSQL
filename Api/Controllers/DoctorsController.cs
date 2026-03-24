using Application.DTOs.Doctor;
using Application.Services.Interfaces;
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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorResponseDto>>> GetAllDoctors()
    {
        return Ok(await _service.GetAllDoctorsAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> GetDoctorById(int id)
    {
        return Ok(await _service.GetDoctorByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<DoctorResponseDto>> CreateDoctor(DoctorRequestDto dto)
    {
        return Ok(await _service.CreateDoctorAsync(dto));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> UpdateDoctor(int id, DoctorUpdateDto dto)
    {
        return Ok(await _service.UpdateDoctorAsync(id, dto));
    }
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> DeleteDoctor(int id)
    {
        return Ok(await _service.DeleteDoctorAsync(id));
    } 
}

