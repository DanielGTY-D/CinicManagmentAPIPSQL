using Application.DTOs.Nomina;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class NominaService : INominaService
{
    private readonly IUnitOfWork _uow;

    public NominaService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<NominaResponseDto>> GetAllNominasAsync()
    {
        var response = await _uow.Nominas.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<NominaResponseDto> GetNominaByIdAsync(int id)
    {
        var response = await _uow.Nominas.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Nomina not found");

        return MapToResponseDto(response);
    }

    public async Task<NominaResponseDto> CreateNominaAsync(NominaRequestDto dto)
    {
        var request = new Nomina
        {
            PaymentDate = dto.PaymentDate,
            Amount = dto.Amount,
            PaymentStatus = dto.PaymentStatus,
            EmployeeId = dto.EmployeeId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Nominas.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating nomina");

        return MapToResponseDto(request);
    }

    public async Task<NominaResponseDto> UpdateNominaAsync(int id, NominaUpdateDto dto)
    {
        var nomina = await _uow.Nominas.GetByIdAsync(id);

        if (nomina is null)
            throw new NotFoundException("Nomina not found");

        nomina.PaymentDate = dto.PaymentDate;
        nomina.Amount = dto.Amount;
        nomina.PaymentStatus = dto.PaymentStatus;
        nomina.UpdatedAt = DateTime.UtcNow;

        await _uow.Nominas.UpdateAsync(nomina);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating nomina");

        return MapToResponseDto(nomina);
    }

    public async Task<NominaResponseDto> DeleteNominaAsync(int id)
    {
        var nomina = await _uow.Nominas.GetByIdAsync(id);

        if (nomina is null)
            throw new NotFoundException("Nomina not found");

        await _uow.Nominas.RemoveAsync(nomina);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting nomina");

        return MapToResponseDto(nomina);
    }

    private NominaResponseDto MapToResponseDto(Nomina n)
    {
        return new NominaResponseDto
        {
            Id = n.Id,
            PaymentDate = n.PaymentDate,
            Amount = n.Amount,
            PaymentStatus = n.PaymentStatus,
            CreatedAt = n.CreatedAt,
            UpdatedAt = n.UpdatedAt
        };
    }
}
