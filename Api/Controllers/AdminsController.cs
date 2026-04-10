using Application.DTOs.Admin;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminsController : ControllerBase
    {
        private readonly IAdminService _service;
        public AdminsController(IAdminService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdminResponseDto>>> GetAllAdminsAsync()
        {
            return Ok(await _service.GetAllAdminsAsync());
        }
        
        [Authorize(Roles = "admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AdminResponseDto>> GetAdminByIdAsync(int id)
        {
            return Ok(await _service.GetAdminByIdAsync(id));
        }
        
        [Authorize(Roles = "admin")]
        [HttpPost]
        public async Task<ActionResult<AdminResponseDto>> CreateAdminAsync([FromBody] AdminRequestDto dto)
        {
            var result = await _service.CreateAdminAsync(dto);
            return Created($"admins/{result.Id}", result);
        }
        
        [Authorize(Roles = "admin")]    
        [HttpPut("{id:int}")]
        public async Task<ActionResult<AdminResponseDto>> UpdateAdminAsync(int id, [FromBody] AdminUpdateDto dto)
        {
            return Ok(await _service.UpdateAdminAsync(id, dto));
        }       
        
        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<AdminResponseDto>> DeleteAdminAsync(int id)
        {
            return Ok(await _service.DeleteAdminAsync(id));
        }
    }
}
