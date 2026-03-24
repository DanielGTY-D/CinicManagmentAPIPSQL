using System;
using Application.DTOs.Billing;

namespace Application.Services.Interfaces;

public interface IBillingService
{
    Task<IEnumerable<BillingResponseDto>> GetAllBillingsAsync();
    Task<BillingResponseDto> GetBillingByIdAsync(int id);
    Task<BillingResponseDto> CreateBillingAsync(BillingRequestDto dto);
    Task<BillingResponseDto> UpdateBillingAsync(int id, BillingUpdateDto dto);
    Task<BillingResponseDto> DeleteBillingAsync(int id);
}
