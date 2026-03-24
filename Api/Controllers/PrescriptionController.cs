using Application.DTOs.Prescription;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrescriptionController : ControllerBase
{
    private readonly IPrescriptionService _service;
    public PrescriptionController(IPrescriptionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrescriptionResponseDto>>> GetAllPrescriptionsAsync()
    {
        return Ok(await _service.GetAllPrescriptionsAsync());
    }
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PrescriptionResponseDto>> GetPrescriptionByIdAsync(int id)
    {
        return Ok(await _service.GetPrescriptionByIdAsync(id));
    }
    
    [HttpPost]
    public async Task<ActionResult<PrescriptionResponseDto>> CreatePrescriptionAsync(PrescriptionRequestDto dto)
    {
        var result = await _service.CreatePrescriptionAsync(dto);
        return Created($"prescriptions/{result.Id}", result);
    }
    
    [HttpPut("{id:int}")]
    public async Task<ActionResult<PrescriptionResponseDto>> UpdatePrescriptionAsync(int id, PrescriptionUpdateDto dto)
    {
        return Ok(await _service.UpdatePrescriptionAsync(id, dto));
    }  
    
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<PrescriptionResponseDto>> DeletePrescriptionAsync(int id)
    {
        return Ok(await _service.DeletePrescriptionAsync(id));
    }  
}