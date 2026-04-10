using Application.DTOs.ConsultingRoom;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class ConsultingRoomService : IConsultngRoomService
{
    private readonly IUnitOfWork _uow;

    public ConsultingRoomService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<ConsultingRoomResponseDto>> GetAllConsultingRoomsAsync()
    {
        var response = await _uow.ConsultingRooms.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<ConsultingRoomResponseDto> GetConsultingRoomByIdAsync(int id)
    {
        var response = await _uow.ConsultingRooms.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Consulting room not found");

        return MapToResponseDto(response);
    }

    public async Task<ConsultingRoomResponseDto> CreateConsultingRoomAsync(ConsultingRoomRequestDto dto)
    {
        var request = new ConsultingRoom
        {
            RoomNumber = dto.RoomNumber,
            Floor = dto.Floor,
            IsAvailable = dto.IsAvailable ?? true,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };

        await _uow.ConsultingRooms.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating consulting room");

        return MapToResponseDto(request);
    }

    public async Task<ConsultingRoomResponseDto> UpdateConsultingRoomAsync(int id, ConsultingRoomUpdateDto dto)
    {
        var consultingRoom = await _uow.ConsultingRooms.GetByIdAsync(id);

        if (consultingRoom is null)
            throw new NotFoundException("Consulting room not found");

        consultingRoom.RoomNumber = dto.RoomNumber;
        consultingRoom.Floor = dto.Floor;
        consultingRoom.IsAvailable = dto.IsAvailable ?? true;
        consultingRoom.UpdatedAt = DateTime.UtcNow;

        await _uow.ConsultingRooms.UpdateAsync(consultingRoom);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating consulting room");

        return MapToResponseDto(consultingRoom);
    }

    public async Task<ConsultingRoomResponseDto> DeleteConsultingRoomAsync(int id)
    {
        var consultingRoom = await _uow.ConsultingRooms.GetByIdAsync(id);

        if (consultingRoom is null)
            throw new NotFoundException("Consulting room not found");

        await _uow.ConsultingRooms.RemoveAsync(consultingRoom);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting consulting room");

        return MapToResponseDto(consultingRoom);
    }

    private ConsultingRoomResponseDto MapToResponseDto(ConsultingRoom c)
    {
        return new ConsultingRoomResponseDto
        {
            Id = c.Id,
            RoomNumber = c.RoomNumber,
            Floor = c.Floor,
            IsAvailable = c.IsAvailable,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt,
            IsActive = c.IsActive,
            IsDeleted = c.IsDeleted,
            DesactivationReason = c.DesactivationReason
        };
    }
}
