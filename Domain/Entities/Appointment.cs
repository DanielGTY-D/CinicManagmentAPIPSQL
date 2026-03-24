using Domain.Enums;

namespace Domain.Entities;

public class Appointment : SimpleBaseEntity
{
    public DateTime Date { get; set; }
    public AppointmentStatus Status { get; set; }

    // fk
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;
    public int SpecialtyId { get; set; }
    public Speciality Specialty { get; set; } = null!;
    public int ConsultingRoomId { get; set; }
    public ConsultingRoom ConsultingRoom { get; set; } = null!;
    // nav prop
    public Billing? Billing { get; set; }
    public Diagnostic? Diagnostic { get; set; }
}
