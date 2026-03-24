using System;
using Application.DTOs.Billing;
using Application.DTOs.Diagnostic;
using Domain.Enums;


namespace Application.DTOs.Appointment;

public class AppointmentUpdateDto
{
    public DateTime Date { get; set; }
    public AppointmentStatus Status { get; set; }

    // fk
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int SpecialtyId { get; set; }
    public int ConsultingRoomId { get; set; }
    // nav prop
    public BillingUpdateDto? Billing { get; set; }
    public DiagnosticUpdateDto? Diagnostic { get; set; }
}
