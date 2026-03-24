using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Appointment>> GetAllAsync()
    {
        return await _context.Appointments
            .Include( a => a.Patient )
            .Include( a => a.Doctor)
            .Include( a => a.Specialty)
            .Include( a => a.ConsultingRoom)
            .Include( a => a.Billing)
            .Include( a => a.Diagnostic )
            .ToListAsync();
    }

    public override async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include( a => a.Patient )
            .Include( a => a.Doctor)
            .Include( a => a.Specialty)
            .Include( a => a.ConsultingRoom)
            .Include( a => a.Billing)
            .Include( a => a.Diagnostic )
            .FirstOrDefaultAsync( a => a.Id == id );
    }
}