namespace Domain.Entities;

public abstract class BaseEntity : SimpleBaseEntity
{
    // Soft Delete and Active Status
    public bool IsActive { get; set; } = true;
    public string? DesactivationReason { get; set; }
}
