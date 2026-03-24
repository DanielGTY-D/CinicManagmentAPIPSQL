using Domain.Enums;

namespace Domain.Entities;

public class Employee : BaseEntity
{
    public EmployeeType EmployeeType { get; set; }
    public decimal BaseSalary { get; set; }
    public DateTime HiredDate { get; set; }

    // fk
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // nav props
    public ICollection<Nomina> Nominas { get; set; } = [];
    public Doctor? Doctor { get; set; }
}
