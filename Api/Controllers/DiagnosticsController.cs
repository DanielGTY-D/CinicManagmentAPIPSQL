using Application.DTOs.Diagnostic;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosticsController : ControllerBase
    {
        private readonly IDiagnosticService _service;
        public DiagnosticsController(IDiagnosticService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin, doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DiagnosticResponseDto>>> GetAllDiagnosticsAsync()
        {
            return Ok(await _service.GetAllDiagnosticsAsync());
        }
        
        [Authorize(Roles = "admin, doctor, patient")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DiagnosticResponseDto>> GetDiagnosticByIdAsync(int id)
        {
            return Ok(await _service.GetDiagnosticByIdAsync(id));
        }

        [Authorize(Roles = "doctor, admin")]
        [HttpPost]
        public async Task<ActionResult<DiagnosticResponseDto>> CreateDiagnosticAsync([FromBody] DiagnosticRequestDto dto)
        {
            var result = await _service.CreateDiagnosticAsync(dto);
            return Created($"diagnostics/{result.Id}", result);
        }
        
        [Authorize(Roles = "doctor, admin")]      
        [HttpPut("{id:int}")]
        public async Task<ActionResult<DiagnosticResponseDto>> UpdateDiagnosticAsync(int id, [FromBody] DiagnosticUpdateDto dto)
        {
            return Ok(await _service.UpdateDiagnosticAsync(id, dto));
        }       
        
        [Authorize(Roles = "doctor, admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<DiagnosticResponseDto>> DeleteDiagnosticAsync(int id)
        {
            return Ok(await _service.DeleteDiagnosticAsync(id));
        }
    }
}
