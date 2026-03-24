namespace Domain.Entities;

public class Patient : BaseEntity
{
    public string Curp { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string BloodGroup { get; set; } = string.Empty;
    public string Allergies { get; set; } = string.Empty;
    // fk
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    // nav prop
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<Billing> Billings { get; set; } = [];
    public ICollection<Insurance> Insurances { get; set; } = [];
    public ICollection<MedicalHistory> MedicalHistories { get; set; } = [];
}
