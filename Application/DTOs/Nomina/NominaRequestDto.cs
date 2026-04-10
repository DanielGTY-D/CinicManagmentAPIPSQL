using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Nomina;

public class NominaRequestDto
{
    [Required(ErrorMessage = "La fecha de pago es requerida")]
    [DataType(DataType.Date)]
    public DateTime PaymentDate { get; set; }

    [Required(ErrorMessage = "El monto es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "El estado de pago es requerido")]
    [EnumDataType(typeof(PaymentStatus), ErrorMessage = "El estado de pago no es válido")]
    public PaymentStatus PaymentStatus { get; set; }

    [Required(ErrorMessage = "El empleado es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un empleado válido")]
    public int EmployeeId { get; set; }
}