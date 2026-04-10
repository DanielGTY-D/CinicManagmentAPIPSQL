using Application.DTOs.Nomina;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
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
        
        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NominaResponseDto>>> GetAllNominasAsync()
        {
            return Ok(await _service.GetAllNominasAsync());
        }
        
        [Authorize(Roles = "admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<NominaResponseDto>> GetNominaByIdAsync(int id)
        {
            return Ok(await _service.GetNominaByIdAsync(id));
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<NominaResponseDto>> CreateNominaAsync( [FromBody] NominaRequestDto dto)
        {
            var result = await _service.CreateNominaAsync(dto);
            return Created($"nominas/{result.Id}", result);
        }
        
        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<NominaResponseDto>> UpdateNominaAsync(int id, [FromBody] NominaUpdateDto dto)
        {
            return Ok(await _service.UpdateNominaAsync(id, dto));
        }       
        
        [Authorize(Roles = "admin")] 
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<NominaResponseDto>> DeleteNominaAsync(int id)
        {
            return Ok(await _service.DeleteNominaAsync(id));
        }
    }
}
