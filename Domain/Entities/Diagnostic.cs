namespace Domain.Entities;

public class Diagnostic : SimpleBaseEntity
{
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    // fk
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
    // nav prop
    public ICollection<Prescription> Prescriptions { get; set; } = [];
}
