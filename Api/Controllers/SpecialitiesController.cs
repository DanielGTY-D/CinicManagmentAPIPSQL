using Application.DTOs.Speciality;
using Application.Services.Interfaces;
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
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpecialityResponseDto>>> GetAllSpecialitiesAsync()
        {
            return Ok(await _service.GetAllSpecialitiesAsync());
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SpecialityResponseDto>> GetSpecialityByIdAsync(int id)
        {
            return Ok(await _service.GetSpecialityByIdAsync(id));
        }
        
        [HttpPost]
        public async Task<ActionResult<SpecialityResponseDto>> CreateSpecialityAsync(SpecialityRequestDto dto)
        {
            var result = await _service.CreateSpecialityAsync(dto);
            return Created($"specialities/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<SpecialityResponseDto>> UpdateSpecialityAsync(int id, SpecialityUpdateDto dto)
        {
            return Ok(await _service.UpdateSpecialityAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<SpecialityResponseDto>> DeleteSpecialityAsync(int id)
        {
            return Ok(await _service.DeleteSpecialityAsync(id));
        }       
    }
}
