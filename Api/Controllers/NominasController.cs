using Application.DTOs.Nomina;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NominasController : ControllerBase
    {
        private readonly INominaService _service;
        public NominasController(INominaService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NominaResponseDto>>> GetAllNominasAsync()
        {
            return Ok(await _service.GetAllNominasAsync());
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<NominaResponseDto>> GetNominaByIdAsync(int id)
        {
            return Ok(await _service.GetNominaByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<NominaResponseDto>> CreateNominaAsync(NominaRequestDto dto)
        {
            var result = await _service.CreateNominaAsync(dto);
            return Created($"nominas/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<NominaResponseDto>> UpdateNominaAsync(int id, NominaUpdateDto dto)
        {
            return Ok(await _service.UpdateNominaAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<NominaResponseDto>> DeleteNominaAsync(int id)
        {
            return Ok(await _service.DeleteNominaAsync(id));
        }
    }
}
