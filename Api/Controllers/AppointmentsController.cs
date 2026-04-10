using Application.DTOs.Appointment;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = "admin, doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAllAppointmentsAsync()
        {
            return Ok(await _service.GetAllAppointmentsAsync());
        }

        [Authorize(Roles = "admin, doctor, patient")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentResponseDto>> GetAppointmentByIdAsync(int id)
        {
            return Ok(await _service.GetAppointmentById(id));
        }

        [Authorize(Roles = "admin, doctor, patient")]
        [HttpPost]
        public async Task<ActionResult<AppointmentResponseDto>> CreateAppointmentAsync([FromBody] AppointmentRequestDto dto)
        {
            var result = await _service.CreateAppointmentAsync(dto);
            return Created($"appointments/{result.Id}", result);
        }

        [Authorize(Roles = "admin, doctor, patient")]     
        [HttpPut("{id:int}")]
        public async Task<ActionResult<AppointmentResponseDto>> UpdateAppointmentAsync(int id, [FromBody] AppointmentUpdateDto dto)
        {
            return Ok(await _service.UpdateAppointmentAsync(id, dto));
        }

        [Authorize(Roles = "admin, doctor, patient")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<AppointmentResponseDto>> DeleteAppointmentAsync(int id)
        {
            return Ok(await _service.DeleteAppointmentAsync(id));
        }
    }
}