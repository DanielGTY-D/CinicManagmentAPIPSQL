using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.External.Cloudinary;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public UnitOfWork(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        Admins = new AdminRepository(_context);
        Appointments = new AppointmentRepository(_context);
        Billings = new BillingRepository(_context);
        ConsultingRooms = new ConsultingRoomRepository(_context);
        Diagnostics = new DiagnosticRepository(_context);
        Doctors = new DoctorRepository(_context);
        DoctorSchedules = new DoctorScheduleRepository(_context);
        Employees = new EmployeeRepository(_context);
        Insurances = new InsuranceRepository(_context);
        MedicalHistories = new MedicalHistoryRepository(_context);
        Nominas = new NominaRepository(_context);
        Patients = new PatientRepository(_context);
        Prescriptions = new PrescriptionRepository(_context);
        Roles = new RoleRepository(_context);
        Specialities = new SpecialityRepository(_context);
        Users = new UserRepository(_context);
        UploadImages = new UploadImageRepository(_configuration);
    }

    public IAdminRepository Admins { get; private set; }
    public IAppointmentRepository Appointments { get; private set; }
    public IBillingRepository Billings { get; private set; }
    public IConsultingRoomRepository ConsultingRooms { get; private set; }
    public IDiagnosticRepository Diagnostics { get; private set; }
    public IDoctorRepository Doctors { get; private set; }
    public IDoctorScheduleRepository DoctorSchedules { get; private set; }
    public IEmployeeRepository Employees { get; private set; }
    public IInsuranceRepository Insurances { get; private set; }
    public IMedicalHistoryRepository MedicalHistories { get; private set; }
    public INominaRepository Nominas { get; private set; }
    public IPatientRepository Patients { get; private set; }
    public IPrescriptionRepository Prescriptions { get; private set; }
    public IRoleRepository Roles { get; private set; }
    public ISpecialityRepository Specialities { get; private set; }
    public IUserRepository Users { get; private set; }
    public IUploadImageRepository UploadImages { get; }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
    public void Dispose()
    {
        // TODO release managed resources here
        _context.Dispose();
    }
}