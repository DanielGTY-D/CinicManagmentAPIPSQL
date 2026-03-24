using System;
using Domain.Enums;

namespace Application.DTOs.Billing;

public class BillingRequestDto
{
    public int Amount { get; set; }
    public PaymentMethods PaymentMethod { get; set; }
    public Guid InvoiceNumber { get; set; }
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
}
