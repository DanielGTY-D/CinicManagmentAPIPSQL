using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class DiagnosticRepository : GenericRepository<Diagnostic>, IDiagnosticRepository
{
    public DiagnosticRepository(AppDbContext context) : base(context)
    {
    }
}