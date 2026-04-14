using CloudinaryDotNet.Actions;

namespace Domain.Interfaces;

public interface IUploadImageRepository
{
    Task<ImageUploadResult>  UploadImageAsync(ImageUploadParams uploadParams);
    Task<GetResourceResult> GetImageDetailsAsync(GetResourceParams resourceParams);
}