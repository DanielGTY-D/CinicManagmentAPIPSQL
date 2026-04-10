using Application.DTOs.Billing;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingsController : ControllerBase
    {
        private readonly IBillingService _service;
        public BillingsController(IBillingService service)
        {
            _service = service;
        }
        
        [Authorize(Roles = "admin, doctor")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BillingResponseDto>>> GetAllBillingsAsync()
        {
            return Ok(await _service.GetAllBillingsAsync());
        }
        
        [Authorize(Roles = "admin, doctor, patient")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BillingResponseDto>> GetBillingByIdAsync(int id)
        {
            return Ok(await _service.GetBillingByIdAsync(id));
        }
        
        [Authorize(Roles = "admin, doctor")]
        [HttpPost]
        public async Task<ActionResult<BillingResponseDto>> CreateBillingAsync([FromBody] BillingRequestDto dto)
        {
            var result = await _service.CreateBillingAsync(dto);
            return Created($"billings/{result.Id}", result);
        }
        
        [Authorize(Roles = "admin, doctor")]     
        [HttpPut("{id:int}")]
        public async Task<ActionResult<BillingResponseDto>> UpdateBillingAsync(int id, [FromBody] BillingUpdateDto dto)
        {
            return Ok(await _service.UpdateBillingAsync(id, dto));
        }       
        
        [Authorize(Roles = "admin, doctor")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<BillingResponseDto>> DeleteBillingAsync(int id)
        {
            return Ok(await _service.DeleteBillingAsync(id));
        }
    }
}
