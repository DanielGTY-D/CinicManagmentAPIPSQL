using Application.DTOs.Patient;
using Application.Services.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;
        public PatientsController(IPatientService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin, doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientResponseDto>>> GetAllPatientsAsync()
        {
            return Ok(await _service.GetAllPatientsAsync());
        }

        [Authorize(Roles = "admin, doctor, patient")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PatientResponseDto>> GetPatientById(int id)
        {
            return Ok(await _service.GetPatientByIdAsync(id));
        }
        
        [Authorize(Roles = "admin, doctor, patient")]
        [HttpPost]
        public async Task<ActionResult<PatientResponseDto>> CreatePatient([FromBody] PatientRequestDto dto)
        {
            var result = await _service.CreatePatientAsync(dto);
            return Created($"patients/{result.Id}", result);
        }
        
        [Authorize(Roles = "admin, doctor, patient")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PatientResponseDto>> UpdatePatient(int id, [FromBody] PatientUpdateDto dto)
        {
            return Ok(await _service.UpdatePatientAsync(id, dto));
        }       
        
        [Authorize(Roles = "admin, doctor")]  
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<PatientResponseDto>> DeletePatientAsync(int id)
        {
            return Ok(await _service.DeletePatientAsync(id));
        }      
    }
}
