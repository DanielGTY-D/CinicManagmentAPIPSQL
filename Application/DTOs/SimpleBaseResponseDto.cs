namespace Application.DTOs;

public abstract class SimpleBaseResponseDto
{
    public int Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
