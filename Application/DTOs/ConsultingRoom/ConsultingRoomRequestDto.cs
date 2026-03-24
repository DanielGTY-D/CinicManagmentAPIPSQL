using System;

namespace Application.DTOs.ConsultingRoom;

public class ConsultingRoomRequestDto
{
    public int RoomNumber { get; set; }
    public int Floor { get; set; }
    public bool IsAvailable { get; set; }
}
