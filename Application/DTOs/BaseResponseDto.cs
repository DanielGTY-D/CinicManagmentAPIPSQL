namespace Application.DTOs;

public abstract class BaseResponseDto : SimpleBaseResponseDto
{
    public bool? IsDeleted { get; set; }
    public bool? IsActive { get; set; }
    public string? DesactivationReason { get; set; }
}
