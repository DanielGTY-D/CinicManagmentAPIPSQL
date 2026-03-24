using Application.DTOs.Admin;
using Application.Services.Interfaces;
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
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdminResponseDto>>> GetAllAdminsAsync()
        {
            return Ok(await _service.GetAllAdminsAsync());
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AdminResponseDto>> GetAdminByIdAsync(int id)
        {
            return Ok(await _service.GetAdminByIdAsync(id));
        }
        
        [HttpPost]
        public async Task<ActionResult<AdminResponseDto>> CreateAdminAsync(AdminRequestDto dto)
        {
            var result = await _service.CreateAdminAsync(dto);
            return Created($"admins/{result.Id}", result);
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<AdminResponseDto>> UpdateAdminAsync(int id, AdminUpdateDto dto)
        {
            return Ok(await _service.UpdateAdminAsync(id, dto));
        }       
        
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<AdminResponseDto>> DeleteAdminAsync(int id)
        {
            return Ok(await _service.DeleteAdminAsync(id));
        }
    }
}
