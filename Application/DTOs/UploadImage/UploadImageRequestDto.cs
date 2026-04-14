using CloudinaryDotNet;

namespace Application.DTOs.UploadImage;

public class UploadImageRequestDto
{
    public string FileName { get; set; } = string.Empty;
    public Stream? ImageStream { get; set; }
    public string Format { get; set; } = string.Empty;
}