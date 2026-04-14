namespace Domain.Entities;

public class User : BaseEntity
{
    public string? Username { get; set; }
    public string? ProfileImage { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public bool IsAssigned { get; set; } = false;
    // FK
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!; 
    // Navigation properties for related entities
    public Admin? Admin { get; set; } = null;
    public Employee? Employee { get; set; } = null;
    public Patient? Patient { get; set; } = null;
}
