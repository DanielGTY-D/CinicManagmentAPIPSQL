using Application.DTOs.ConsultingRoom;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultingRoomsController : ControllerBase
    {
        private readonly IConsultngRoomService _service;

        public ConsultingRoomsController(IConsultngRoomService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConsultingRoomResponseDto>>> GetAllConsultingRoomsAsync()
        {
            return Ok(await _service.GetAllConsultingRoomsAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ConsultingRoomResponseDto>> GetConsultingRoomByIdAsync(int id)
        {
            return Ok(await _service.GetConsultingRoomByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<ConsultingRoomResponseDto>> CreateConsultingRoomAsync(
            ConsultingRoomRequestDto dto)
        {
            var result = await _service.CreateConsultingRoomAsync(dto);
            return Created($"consultingRooms/{result.Id}", result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ConsultingRoomResponseDto>> UpdateConsultingRoomAsync(int id,
            ConsultingRoomUpdateDto dto)
        {
            return Ok(await _service.UpdateConsultingRoomAsync(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ConsultingRoomResponseDto>> DeleteConsultingRoomAsync(int id)
        {
            return Ok(await _service.DeleteConsultingRoomAsync(id));
        }
    }
}