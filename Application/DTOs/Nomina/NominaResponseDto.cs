namespace Application.DTOs.Nomina;

using Domain.Enums;

public class NominaResponseDto : SimpleBaseResponseDto
{
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
}
