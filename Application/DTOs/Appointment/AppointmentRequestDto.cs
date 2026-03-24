using System;
using Application.DTOs.Billing;
using Application.DTOs.Diagnostic;
using Domain.Enums;


namespace Application.DTOs.Appointment;

public class AppointmentRequestDto
{
    public DateTime Date { get; set; }
    public AppointmentStatus Status { get; set; }

    // fk
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int SpecialtyId { get; set; }
    public int ConsultingRoomId { get; set; }
    // nav prop
    public BillingRequestDto? Billing { get; set; }
    public DiagnosticRequestDto? Diagnostic { get; set; }
}
