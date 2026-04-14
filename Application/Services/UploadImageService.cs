using Application.DTOs.UploadImage;
using Application.Exceptions;
using Application.Services.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class UploadImageService : IUploadImageService
{
    private readonly IUnitOfWork _uow;

    public UploadImageService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<ImageUploadResult> UploadImageUserProfileAsync(UploadImageRequestDto dto, int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        
        if (user is null)
            throw new NotFoundException("User not found");
        
        var uploadParams = new ImageUploadParams()
        {
            File = new FileDescription(dto.FileName, dto.ImageStream),
            UseFilename = false,
            UniqueFilename = true,
            Overwrite = true,
            Format = dto.Format,
            PublicId = dto.FileName
        };

        var result = await _uow.UploadImages.UploadImageAsync(uploadParams);

        if (result is null)
            throw new ConflictException("Image was not uploaded");

        user.ProfileImage = result.PublicId;

        await _uow.Users.UpdateAsync(user);

        var userUpdateResult = await _uow.CompleteAsync();

        if (userUpdateResult == 0)
            throw new ConflictException("Error while updating user profile image");

        return result;
    }

    public async Task<GetResourceResult> GetImageDetailsAsync(GetResourceParamsRequestDto dto)
    {
        var getResourceParams = new GetResourceParams(dto.PublicId)
        {
            QualityAnalysis = true,
        };
        return await _uow.UploadImages.GetImageDetailsAsync(getResourceParams);
    }
}