using Application.DTOs.Appointment;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(IAppointmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAllAppointmentsAsync()
        {
            return Ok(await _service.GetAllAppointmentsAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentResponseDto>> GetAppointmentByIdAsync(int id)
        {
            return Ok(await _service.GetAppointmentById(id));
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentResponseDto>> CreateAppointmentAsync(AppointmentRequestDto dto)
        {
            var result = await _service.CreateAppointmentAsync(dto);
            return Created($"appointments/{result.Id}", result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<AppointmentResponseDto>> UpdateAppointmentAsync(int id, AppointmentUpdateDto dto)
        {
            return Ok(await _service.UpdateAppointmentAsync(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<AppointmentResponseDto>> DeleteAppointmentAsync(int id)
        {
            return Ok(await _service.DeleteAppointmentAsync(id));
        }
    }
}