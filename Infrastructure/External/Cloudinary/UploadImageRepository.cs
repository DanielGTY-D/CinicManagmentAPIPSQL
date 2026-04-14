using System.Text.Json.Nodes;
using CloudinaryDotNet.Actions;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.External.Cloudinary;

public class UploadImageRepository : IUploadImageRepository
{
    private readonly CloudinaryDotNet.Cloudinary _cloudinary;
    public UploadImageRepository(IConfiguration config)
    {
        _cloudinary = new CloudinaryDotNet.Cloudinary(config["CLOUDINARY_URL"]);
    }

    public async Task<ImageUploadResult> UploadImageAsync(ImageUploadParams uploadParams)
    {
        return await _cloudinary.UploadAsync(uploadParams);
    }

    public async Task<GetResourceResult> GetImageDetailsAsync(GetResourceParams resourceParams)
    {
        return await _cloudinary.GetResourceAsync(resourceParams);
    }
}