using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Billing;

public class BillingRequestDto
{
    [Required(ErrorMessage = "El monto es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
    public int Amount { get; set; }

    [Required(ErrorMessage = "El método de pago es requerido")]
    [EnumDataType(typeof(PaymentMethods), ErrorMessage = "El método de pago no es válido")]
    public PaymentMethods PaymentMethod { get; set; }

    [Required(ErrorMessage = "La cita es requerida")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una cita válida")]
    public int AppointmentId { get; set; }

    [Required(ErrorMessage = "El paciente es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un paciente válido")]
    public int PatientId { get; set; }
}