using Domain.Enums;

namespace Domain.Entities;

public class Billing : SimpleBaseEntity
{
    public int Amount { get; set; }
    public PaymentMethods PaymentMethod { get; set; }
    public Guid InvoiceNumber { get; set; }
    //
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
}
