using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ConsultingRoom;

public class ConsultingRoomRequestDto
{
    [Required(ErrorMessage = "El número de sala es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El número de sala debe ser mayor a 0")]
    public int RoomNumber { get; set; }

    [Required(ErrorMessage = "El piso es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El piso debe ser mayor a 0")]
    public int Floor { get; set; }

    [Required(ErrorMessage = "La disponibilidad es requerida")]
    public bool? IsAvailable { get; set; }
}