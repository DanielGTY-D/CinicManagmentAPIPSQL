using Application.DTOs.Role;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<ActionResult<RoleResponseDto>> GetAll()
        {
            return Ok(await _service.GetAllRolesAsync());
        }

        [Authorize(Roles = "admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleResponseDto>> GetById(int id)
        {
            return Ok(await _service.GetRoleByIdAsync(id));
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<RoleResponseDto>> CreateRole([FromBody] RoleRequestDto dto)
        {
            var result = await _service.CreateRoleAsync(dto);
            return Created($"roles/{result.Id}", result);
        }

        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<RoleResponseDto>> UpdateRole(int id, [FromBody] RoleUpdateDto dto)
        {
            return Ok(await _service.UpdateRoleAsync(id, dto));
        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<RoleResponseDto>> DeleteRole(int id)
        {
            return Ok(await _service.DeleteRoleAsync(id));
        }
    }
}
