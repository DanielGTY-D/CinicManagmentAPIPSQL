using Application.DTOs.UploadImage;
using CloudinaryDotNet.Actions;

namespace Application.Services.Interfaces;

public interface IUploadImageService
{
    Task<ImageUploadResult>  UploadImageUserProfileAsync(UploadImageRequestDto dto, int userId);
    Task<GetResourceResult> GetImageDetailsAsync(GetResourceParamsRequestDto dto);
}