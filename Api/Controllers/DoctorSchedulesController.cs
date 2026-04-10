using Application.DTOs.DoctorSchedule;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorSchedulesController : ControllerBase
    {
        private readonly IDoctorScheduleService _service;
        public DoctorSchedulesController(IDoctorScheduleService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "doctor, admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorScheduleResponseDto>>> GetAllDoctorSchedulesAsync()
        {
            return Ok(await _service.GetAllDoctorSchedulesAsync());
        }
        
        [Authorize(Roles = "doctor, admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorScheduleResponseDto>> GetDoctorScheduleByIdAsync(int id)
        {
            return Ok(await _service.GetDoctorScheduleByIdAsync(id));
        }

        [Authorize(Roles = "doctor, admin")]
        [HttpPost]
        public async Task<ActionResult<DoctorScheduleResponseDto>> CreateDoctorScheduleAsync(
             [FromBody] DoctorScheduleRequestDto dto)
        {
            var result = await _service.CreateDoctorScheduleAsync(dto);
            return Created($"doctorSchedules/{result.Id}", result);
        }
        
        [Authorize(Roles = "doctor, admin")]      
        [HttpPut("{id:int}")]
        public async Task<ActionResult<DoctorScheduleResponseDto>> UpdateDoctorScheduleAsync(int id, [FromBody] DoctorScheduleUpdateDto dto)
        {
            return Ok(await _service.UpdateDoctorScheduleAsync(id, dto));
        }       
        
        [Authorize(Roles = "doctor, admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<DoctorScheduleResponseDto>> DeleteDoctorScheduleAsync(int id)
        {
            return Ok(await _service.DeleteDoctorScheduleAsync(id));
        }
    }
}
