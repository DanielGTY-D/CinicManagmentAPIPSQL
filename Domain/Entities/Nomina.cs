using Domain.Enums;

namespace Domain.Entities;

public class Nomina : SimpleBaseEntity
{
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    //
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
}
