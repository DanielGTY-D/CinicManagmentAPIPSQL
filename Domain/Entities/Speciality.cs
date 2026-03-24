namespace Domain.Entities;

public class Speciality : SimpleBaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    //
    public ICollection<Doctor> Doctors { get; set; } = [];
    public ICollection<Appointment> Appointment { get; set; } = [];
}
