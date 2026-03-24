namespace Domain.Entities;

public class ConsultingRoom : BaseEntity
{
    public int RoomNumber { get; set; }
    public int Floor { get; set; }
    public bool IsAvailable { get; set; }
    //
    public ICollection<Doctor> Doctors { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
}
