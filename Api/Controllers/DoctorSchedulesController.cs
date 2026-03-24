using Application.DTOs.DoctorSchedule;
using Application.Services.Interfaces;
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
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorScheduleResponseDto>>> GetAllDoctorSchedulesAsync()
        {
            return Ok(await _service.GetAllDoctorSchedulesAsync());
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorScheduleResponseDto>> GetDoctorScheduleByIdAsync(int id)
        {
            return Ok(await _service.GetDoctorScheduleByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<DoctorScheduleResponseDto>> CreateDoctorScheduleAsync(
            DoctorScheduleRequestDto dto)
        {
            var result = await _service.CreateDoctorScheduleAsync(dto);
            return Created($"doctorSchedules/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<DoctorScheduleResponseDto>> UpdateDoctorScheduleAsync(int id, DoctorScheduleUpdateDto dto)
        {
            return Ok(await _service.UpdateDoctorScheduleAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<DoctorScheduleResponseDto>> DeleteDoctorScheduleAsync(int id)
        {
            return Ok(await _service.DeleteDoctorScheduleAsync(id));
        }
    }
}
