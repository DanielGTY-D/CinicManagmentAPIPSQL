using System.ComponentModel.DataAnnotations;
using Application.DTOs.Billing;
using Application.DTOs.Diagnostic;
using Domain.Enums;

namespace Application.DTOs.Appointment;

public class AppointmentRequestDto
{
    [Required(ErrorMessage = "La fecha es requerida")]
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "El estado es requerido")]
    [EnumDataType(typeof(AppointmentStatus), ErrorMessage = "El estado no es válido")]
    public AppointmentStatus Status { get; set; }

    [Required(ErrorMessage = "El paciente es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un paciente válido")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "El doctor es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un doctor válido")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "La especialidad es requerida")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una especialidad válida")]
    public int SpecialtyId { get; set; }

    [Required(ErrorMessage = "El consultorio es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un consultorio válido")]
    public int ConsultingRoomId { get; set; }

    public BillingRequestDto? Billing { get; set; }
    public DiagnosticRequestDto? Diagnostic { get; set; }
}