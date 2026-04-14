using Domain.Entities;

namespace Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IAdminRepository Admins { get; }
    IAppointmentRepository Appointments { get; }
    IBillingRepository Billings { get; }
    IConsultingRoomRepository ConsultingRooms { get; }
    IDiagnosticRepository Diagnostics { get; }
    IDoctorRepository Doctors { get; }
    IDoctorScheduleRepository DoctorSchedules { get; }
    IEmployeeRepository Employees { get; }
    IInsuranceRepository Insurances { get; }
    IMedicalHistoryRepository MedicalHistories { get; }
    INominaRepository Nominas { get; }
    IPatientRepository Patients { get; }
    IPrescriptionRepository Prescriptions { get; }
    IRoleRepository Roles { get; }
    ISpecialityRepository Specialities { get; }
    IUserRepository Users { get; }
    IUploadImageRepository UploadImages { get; }
    Task<int> CompleteAsync();
}
