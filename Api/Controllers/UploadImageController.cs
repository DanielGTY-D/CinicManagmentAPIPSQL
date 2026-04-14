using Application.DTOs.UploadImage;
using Application.Services.Interfaces;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Mvc;

namespace ClinicMangmentAPIPSQL.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadImageController : ControllerBase
{
    private readonly IUploadImageService _service;

    public UploadImageController(IUploadImageService service)
    {
        _service = service;
    }

    [HttpPost("update-profile-photo/{userId:int}")]
    public async Task<ActionResult<ImageUploadResult>> UploadProfileImageAsync(IFormFile image, [FromRoute] int userId, [FromQuery] string? fileName)
    {
        Stream imageStream = image.OpenReadStream();
        var uploadImageRequestDto = new UploadImageRequestDto()
        {
            ImageStream =  imageStream,
            FileName = fileName ?? $"profile-{userId}/{Guid.NewGuid()}",
            Format = "webp"
        };
        return Ok(await _service.UploadImageUserProfileAsync(uploadImageRequestDto, userId));
    }

    [HttpGet("get-image-details")]
    public async Task<ActionResult<GetResourceResult>> GetImageAsync([FromQuery] GetResourceParamsRequestDto dto)
    {
        return Ok(await _service.GetImageDetailsAsync(dto));
    }
}