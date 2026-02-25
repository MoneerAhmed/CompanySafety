using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CompanySafety.Domain.Entities;

namespace CompanySafety.Application.Interfaces;

public interface IMaintenanceVisitRepository
{
    Task AddAsync(MaintenanceVisit visit);
    Task<MaintenanceVisit?> GetByIdAsync(Guid id);
    Task<bool> HasConflictAsync(Guid managerId, DateTime start, DateTime end);
    Task SaveChangesAsync();
}
