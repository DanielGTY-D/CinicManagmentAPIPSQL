using Application.DTOs.MedicalHistory;
using Application.Services.Interfaces;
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
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalHistoryResponseDto>>> GetAllMedicalHistoriesAsync()
        {
            return Ok(await _service.GetAllMedicalHistoriesAsync());
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MedicalHistoryResponseDto>> GetMedicalHistoryByIdAsync(int id)
        {
            return Ok(await _service.GetMedicalHistoryByIdAsync(id));
        }
        
        [HttpPost]
        public async Task<ActionResult<MedicalHistoryResponseDto>> CreateMedicalHistoryAsync(MedicalHistoryRequestDto dto)
        {
            var result = await _service.CreateMedicalHistoryAsync(dto);
            return Created($"medicalHistories/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<MedicalHistoryResponseDto>> UpdateMedicalHistoryAsync(int id, MedicalHistoryUpdateDto dto)
        {
            return Ok(await _service.UpdateMedicalHistoryAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<MedicalHistoryResponseDto>> DeleteMedicalHistoryAsync(int id)
        {
            return Ok(await _service.DeleteMedicalHistoryAsync(id));
        }
    }
}
