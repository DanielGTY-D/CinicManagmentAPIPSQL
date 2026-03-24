using Application.DTOs.Diagnostic;
using Application.Services.Interfaces;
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
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DiagnosticResponseDto>>> GetAllDiagnosticsAsync()
        {
            return Ok(await _service.GetAllDiagnosticsAsync());
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DiagnosticResponseDto>> GetDiagnosticByIdAsync(int id)
        {
            return Ok(await _service.GetDiagnosticByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<DiagnosticResponseDto>> CreateDiagnosticAsync(DiagnosticRequestDto dto)
        {
            var result = await _service.CreateDiagnosticAsync(dto);
            return Created($"diagnostics/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<DiagnosticResponseDto>> UpdateDiagnosticAsync(int id, DiagnosticUpdateDto dto)
        {
            return Ok(await _service.UpdateDiagnosticAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<DiagnosticResponseDto>> DeleteDiagnosticAsync(int id)
        {
            return Ok(await _service.DeleteDiagnosticAsync(id));
        }
    }
}
