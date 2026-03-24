using System;
using Application.DTOs.Doctor;

namespace Application.DTOs.ConsultingRoom;

public class ConsultingRoomResponseDto : BaseResponseDto
{
    public int RoomNumber { get; set; }
    public int Floor { get; set; }
    public bool IsAvailable { get; set; }
    // public IEnumerable<DoctorResponseDto> Doctors { get; set; } = null!; 
}
