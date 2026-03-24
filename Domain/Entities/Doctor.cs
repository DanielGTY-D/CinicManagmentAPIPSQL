namespace Domain.Entities;

public class Doctor : BaseEntity
{
    public string LicenseNumber { get; set; } = string.Empty;
    // fk
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public int SpecialityId { get; set; }
    public Speciality Speciality { get; set; } = null!;
    public int ConsultingRoomId { get; set; }
    public ConsultingRoom ConsultingRoom { get; set; } = null!;
    // nav prop
    public ICollection<DoctorSchedule?> DoctorSchedules { get; set; } = [];
    public ICollection<Appointment?> Appointments { get; set; } = [];
    public ICollection<MedicalHistory?> MedicalHistories { get; set; } = [];
}
