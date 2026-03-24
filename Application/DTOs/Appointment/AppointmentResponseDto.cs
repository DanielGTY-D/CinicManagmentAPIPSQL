using System;
using Application.DTOs.Billing;
using Application.DTOs.ConsultingRoom;
using Application.DTOs.Diagnostic;
using Application.DTOs.Doctor;
using Application.DTOs.Patient;
using Application.DTOs.Speciality;
using Domain.Enums;

namespace Application.DTOs.Appointment;

public class AppointmentResponseDto : SimpleBaseResponseDto
{
    public DateTime Date { get; set;}
    public AppointmentStatus Status { get; set; }
    public PatientResponseDto Patient { get; set; } = null!;
    public DoctorResponseDto Doctor { get; set; } = null!;
    public SpecialityResponseDto Speciality { get; set; } = null!;
    public ConsultingRoomResponseDto ConsultingRoom { get; set; } = null!;
    public BillingResponseDto? Billing { get; set; }
    public DiagnosticResponseDto? Diagnostic { get; set; }
}
