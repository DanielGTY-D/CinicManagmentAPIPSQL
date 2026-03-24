using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Speciality> Specialities { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<Nomina> Nominas { get; set; }
    public DbSet<MedicalHistory> MedicalHistories { get; set; }
    public DbSet<Insurance> Insurances { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
    public DbSet<Diagnostic> Diagnostics { get; set; }
    public DbSet<ConsultingRoom> ConsultingRooms { get; set; }
    public DbSet<Billing> Billings { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // lee todos los archivos que hereden de IEntityTypeConfiguration
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
