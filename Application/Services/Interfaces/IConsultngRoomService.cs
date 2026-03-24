using Application.DTOs.ConsultingRoom;

namespace Application.Services.Interfaces;

public interface IConsultngRoomService
{
    Task<IEnumerable<ConsultingRoomResponseDto>> GetAllConsultingRoomsAsync();
    Task<ConsultingRoomResponseDto> GetConsultingRoomByIdAsync(int id);
    Task<ConsultingRoomResponseDto> CreateConsultingRoomAsync(ConsultingRoomRequestDto dto);
    Task<ConsultingRoomResponseDto> UpdateConsultingRoomAsync(int id, ConsultingRoomUpdateDto dto);
    Task<ConsultingRoomResponseDto> DeleteConsultingRoomAsync(int id);
}
