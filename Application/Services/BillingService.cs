using Application.DTOs.Billing;
using Application.DTOs.Patient;
using Application.DTOs.Role;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class BillingService : IBillingService
{
    private readonly IUnitOfWork _uow;

    public BillingService(IUnitOfWork unitOfWork)
    {
        _uow = unitOfWork;
    }

    public async Task<IEnumerable<BillingResponseDto>> GetAllBillingsAsync()
    {
        var response = await _uow.Billings.GetAllAsync();

        return response.Select(MapToResponseDto);
    }

    public async Task<BillingResponseDto> GetBillingByIdAsync(int id)
    {
        var response = await _uow.Billings.GetByIdAsync(id);

        if (response is null)
            throw new NotFoundException("Billing not found");

        return MapToResponseDto(response);
    }

    public async Task<BillingResponseDto> CreateBillingAsync(BillingRequestDto dto)
    {
        var request = new Billing
        {
            Amount = dto.Amount,
            PaymentMethod = dto.PaymentMethod,
            InvoiceNumber = dto.InvoiceNumber,
            AppointmentId = dto.AppointmentId,
            PatientId = dto.PatientId,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Billings.AddAsync(request);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error creating billing");

        return MapToResponseDto(request);
    }

    public async Task<BillingResponseDto> UpdateBillingAsync(int id, BillingUpdateDto dto)
    {
        var billing = await _uow.Billings.GetByIdAsync(id);

        if (billing is null)
            throw new NotFoundException("Billing not found");

        billing.Amount = dto.Amount;
        billing.PaymentMethod = dto.PaymentMethod;
        billing.InvoiceNumber = dto.InvoiceNumber;
        billing.AppointmentId = dto.AppointmentId;
        billing.PatientId = dto.PatientId;
        billing.UpdatedAt = DateTime.UtcNow;

        await _uow.Billings.UpdateAsync(billing);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error updating billing");

        return MapToResponseDto(billing);
    }

    public async Task<BillingResponseDto> DeleteBillingAsync(int id)
    {
        var billing = await _uow.Billings.GetByIdAsync(id);

        if (billing is null)
            throw new NotFoundException("Billing not found");

        await _uow.Billings.RemoveAsync(billing);
        var result = await _uow.CompleteAsync();

        if (result == 0)
            throw new Exception("Error deleting billing");

        return MapToResponseDto(billing);
    }

    private BillingResponseDto MapToResponseDto(Billing b)
    {
        return new BillingResponseDto
        {
            Id = b.Id,
            Amount = b.Amount,
            PaymentMethod = b.PaymentMethod,
            InvoiceNumber = b.InvoiceNumber,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt,
            Patient = b.Patient == null ? null! : new PatientResponseDto
            {
                Id = b.Patient.Id,
                Curp = b.Patient.Curp,
                BirthDate = b.Patient.BirthDate,
                BloodGroup = b.Patient.BloodGroup,
                Allergies = b.Patient.Allergies,
                IsActive = b.Patient.IsActive,
                IsDeleted = b.Patient.IsDeleted,
                CreatedAt = b.Patient.CreatedAt,
                User = b.Patient.User == null ? null! : new UserResponseDto
                {
                    Id = b.Patient.User.Id,
                    Email = b.Patient.User.Email,
                    FirstName = b.Patient.User.FirstName,
                    LastName = b.Patient.User.LastName,
                    Username = b.Patient.User.Username,
                    IsActive = b.Patient.User.IsActive,
                    IsDeleted = b.Patient.User.IsDeleted,
                    CreatedAt = b.Patient.User.CreatedAt,
                    Role = b.Patient.User.Role == null ? null! : new RoleResponseDto
                    {
                        Id = b.Patient.User.Role.Id,
                        Name = b.Patient.User.Role.Name,
                        IsActive = b.Patient.User.Role.IsActive
                    }
                }
            }
        };
    }
}
