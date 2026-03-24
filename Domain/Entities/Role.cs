namespace Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty; // Administrador, Paciente o Empleado
    //
    public ICollection<User>  Users { get; set; } = [];
}
