using Application.DTOs.User;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            return Ok(await _service.GetAllUsersAsync());
        }
    
        [Authorize(Roles = "admin, doctor")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserResponseDto>> GetUserById(int id)
        {
            return Ok( await _service.GetUserByIdAsync(id));
        }

        // Este es para el registro?
        // [HttpPost]
        // public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] UserRequestDto dto)
        // {
        //     var result = await _service.CreateUserAsync(dto);
        //     return Created($"users/{result.Id}", result);
        // }
        
        [Authorize(Roles = "admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserResponseDto>> UpdateUser(
            int id,
            [FromBody] UserUpdateDto dto
        )
        {
            return Ok(await _service.UpdateUserAsync(id, dto));
        }
        
        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<UserResponseDto>> DeleteUser(
            int id,
            string DesactivationReason
        )
        {
            return Ok(await _service.DeleteUserAsync(id, DesactivationReason));
        }
        
        //
        [Authorize(Roles = "admin")]
        [HttpGet("unassigned")]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUnAssignedUsers()
        {
            return Ok(await _service.GetUnassignedUsersAsync());
        }
    }
}
