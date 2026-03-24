using System;
using Domain.Enums;

namespace Application.DTOs.Nomina;

public class NominaRequestDto
{
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public int EmployeeId { get; set; }
}
