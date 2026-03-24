using Application.DTOs.Patient;
using Application.Services.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _service;
        public PatientController(IPatientService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientResponseDto>>> GetAllPatientsAsync()
        {
            return Ok(await _service.GetAllPatientsAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PatientResponseDto>> GetPatientById(int id)
        {
            return Ok(await _service.GetPatientByIdAsync(id));
        }
        
        [HttpPost]
        public async Task<ActionResult<PatientResponseDto>> CreatePatient(PatientRequestDto dto)
        {
            var result = await _service.CreatePatientAsync(dto);
            return Created($"patients/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PatientResponseDto>> UpdatePatient(int id, PatientUpdateDto dto)
        {
            return Ok(await _service.UpdatePatientAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<PatientResponseDto>> DeletePatientAsync(int id)
        {
            return Ok(await _service.DeletePatientAsync(id));
        }      
    }
}
