using Microsoft.EntityFrameworkCore;
using CompanySafety.Application.Interfaces;
using CompanySafety.Domain.Entities;
using CompanySafety.Infrastructure.Data;

namespace CompanySafety.Infrastructure.Repositories;

public class MaintenanceVisitRepository : IMaintenanceVisitRepository
{
    private readonly AppDbContext _context;

    public MaintenanceVisitRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(MaintenanceVisit visit)
    {
        await _context.MaintenanceVisits.AddAsync(visit);
    }

    public async Task<MaintenanceVisit?> GetByIdAsync(Guid id)
    {
        return await _context.MaintenanceVisits.FindAsync(id);
    }

    public async Task<bool> HasConflictAsync(Guid managerId, DateTime start, DateTime end)
    {
        return await _context.MaintenanceVisits
            .AnyAsync(v =>
                v.ProjectManagerId == managerId &&
                !v.IsCancelled &&
                start < v.EndTime &&
                end > v.StartTime);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}