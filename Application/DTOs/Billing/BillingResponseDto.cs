using System;
using Application.DTOs.Patient;
using Domain.Enums;

namespace Application.DTOs.Billing;

public class BillingResponseDto : SimpleBaseResponseDto
{
    public int Amount { get; set; }
    public PaymentMethods PaymentMethod { get; set; }
    public Guid InvoiceNumber { get; set; }
    // TODO: Aggrear los detalles de la cita 
    public PatientResponseDto Patient { get; set; } = null!;
}
