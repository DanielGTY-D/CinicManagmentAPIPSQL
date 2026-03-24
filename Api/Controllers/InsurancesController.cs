using Application.DTOs.insurance;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsurancesController : ControllerBase
    {
        private readonly IInsuranceService _service;

        public InsurancesController(IInsuranceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InsuranceResponseDto>>> GetAllInsurancesAsync()
        {
            return Ok(await _service.GetAllInsurancesAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<InsuranceResponseDto>> GetInsuranceById(int id)
        {
            return Ok(await _service.GetInsuranceByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<InsuranceResponseDto>> CreateInsuranceAsync(InsuranceRequestDto dto)
        {
            var result = await _service.CreateInsuranceAsync(dto);
            return Created($"insurances/{result.Id}", result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<InsuranceResponseDto>> UpdateInsuranceAsync(int id, InsuranceUpdateDto dto)
        {
            return Ok(await _service.UpdateInsuranceAsync(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<InsuranceResponseDto>> DeleteInsuranceAsync(int id)
        {
            return Ok(await _service.DeleteInsuranceAsync(id));
        }
    }
}