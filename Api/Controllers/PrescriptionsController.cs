using Application.DTOs.Prescription;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _service;
    public PrescriptionsController(IPrescriptionService service)
    {
        _service = service;
    }
    
    [Authorize(Roles = "patient, doctor, admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrescriptionResponseDto>>> GetAllPrescriptionsAsync()
    {
        return Ok(await _service.GetAllPrescriptionsAsync());
    }
    
    [Authorize(Roles = "patient, doctor, admin")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PrescriptionResponseDto>> GetPrescriptionByIdAsync(int id)
    {
        return Ok(await _service.GetPrescriptionByIdAsync(id));
    }
    
    [Authorize(Roles = "doctor, admin")]
    [HttpPost]
    public async Task<ActionResult<PrescriptionResponseDto>> CreatePrescriptionAsync([FromBody] PrescriptionRequestDto dto)
    {
        var result = await _service.CreatePrescriptionAsync(dto);
        return Created($"prescriptions/{result.Id}", result);
    }
    
    [Authorize(Roles = "doctor, admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<PrescriptionResponseDto>> UpdatePrescriptionAsync(int id, [FromBody] PrescriptionUpdateDto dto)
    {
        return Ok(await _service.UpdatePrescriptionAsync(id, dto));
    }  
    
    [Authorize(Roles = "doctor, admin")]   
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<PrescriptionResponseDto>> DeletePrescriptionAsync(int id)
    {
        return Ok(await _service.DeletePrescriptionAsync(id));
    }  
}