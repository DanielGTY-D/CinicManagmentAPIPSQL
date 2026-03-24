using Application.DTOs.Nomina;

namespace Application.Services.Interfaces;

public interface INominaService
{
    Task<IEnumerable<NominaResponseDto>> GetAllNominasAsync();
    Task<NominaResponseDto> GetNominaByIdAsync(int id);
    Task<NominaResponseDto> CreateNominaAsync(NominaRequestDto dto);
    Task<NominaResponseDto> UpdateNominaAsync(int id, NominaUpdateDto dto);
    Task<NominaResponseDto> DeleteNominaAsync(int id);

}
