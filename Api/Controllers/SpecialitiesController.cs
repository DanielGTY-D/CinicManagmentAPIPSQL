using Application.DTOs.Speciality;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialitiesController : ControllerBase
    {
        private readonly ISpecialityService _service;

        public SpecialitiesController(ISpecialityService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin, patient, doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpecialityResponseDto>>> GetAllSpecialitiesAsync()
        {
            return Ok(await _service.GetAllSpecialitiesAsync());
        }
        
        [Authorize(Roles = "admin, patient, doctor")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SpecialityResponseDto>> GetSpecialityByIdAsync(int id)
        {
            return Ok(await _service.GetSpecialityByIdAsync(id));
        }
        
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<SpecialityResponseDto>> CreateSpecialityAsync( [FromBody] SpecialityRequestDto dto)
        {
            var result = await _service.CreateSpecialityAsync(dto);
            return Created($"specialities/{result.Id}", result);
        }
        
        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<SpecialityResponseDto>> UpdateSpecialityAsync(int id,[FromBody] SpecialityUpdateDto dto)
        {
            return Ok(await _service.UpdateSpecialityAsync(id, dto));
        }       
        
        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<SpecialityResponseDto>> DeleteSpecialityAsync(int id)
        {
            return Ok(await _service.DeleteSpecialityAsync(id));
        }       
    }
}
