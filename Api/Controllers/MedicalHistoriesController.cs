using Application.DTOs.MedicalHistory;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalHistoriesController : ControllerBase
    {
        private readonly IMedicalHistoryService _service;
        public MedicalHistoriesController(IMedicalHistoryService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin, doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalHistoryResponseDto>>> GetAllMedicalHistoriesAsync()
        {
            return Ok(await _service.GetAllMedicalHistoriesAsync());
        }
        
        [Authorize(Roles = "admin, patient, doctor")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MedicalHistoryResponseDto>> GetMedicalHistoryByIdAsync(int id)
        {
            return Ok(await _service.GetMedicalHistoryByIdAsync(id));
        }
        
        [Authorize(Roles = "doctor, doctor")]
        [HttpPost]
        public async Task<ActionResult<MedicalHistoryResponseDto>> CreateMedicalHistoryAsync( [FromBody] MedicalHistoryRequestDto dto)
        {
            var result = await _service.CreateMedicalHistoryAsync(dto);
            return Created($"medicalHistories/{result.Id}", result);
        }
        
        [Authorize(Roles = "doctor, doctor")]       
        [HttpPut("{id:int}")]
        public async Task<ActionResult<MedicalHistoryResponseDto>> UpdateMedicalHistoryAsync(int id, [FromBody] MedicalHistoryUpdateDto dto)
        {
            return Ok(await _service.UpdateMedicalHistoryAsync(id, dto));
        }       
        
        [Authorize(Roles = "doctor, doctor")]  
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<MedicalHistoryResponseDto>> DeleteMedicalHistoryAsync(int id)
        {
            return Ok(await _service.DeleteMedicalHistoryAsync(id));
        }
    }
}
