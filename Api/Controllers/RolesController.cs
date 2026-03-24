using Application.DTOs.Role;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;

        public RolesController(IRoleService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<RoleResponseDto>> GetAll()
        {
            return Ok(await _service.GetAllRolesAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleResponseDto>> GetById(int id)
        {
            return Ok(await _service.GetRoleByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<RoleResponseDto>> CreateRole(RoleRequestDto dto)
        {
            var result = await _service.CreateRoleAsync(dto);
            return Created($"roles/{result.Id}", result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<RoleResponseDto>> UpdateRole(int id, RoleUpdateDto dto)
        {
            return Ok(await _service.UpdateRoleAsync(id, dto));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<RoleResponseDto>> DeleteRole(int id)
        {
            return Ok(await _service.DeleteRoleAsync(id));
        }
    }
}
