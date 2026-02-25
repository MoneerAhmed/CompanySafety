using CompanySafety.Application.Interfaces;
using CompanySafety.Domain.Entities;

namespace CompanySafety.Application.Features.MaintenanceVisits;

public class CreateMaintenanceVisitHandler
{
    private readonly IMaintenanceVisitRepository _repository;

    public CreateMaintenanceVisitHandler(IMaintenanceVisitRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateMaintenanceVisitCommand command)
    {
        var hasConflict = await _repository.HasConflictAsync(
            command.ManagerId,
            command.StartTime,
            command.EndTime);

        if (hasConflict)
            throw new Exception("Manager already has a visit at this time.");

        var visit = new MaintenanceVisit(
            command.ProjectId,
            command.ManagerId,
            command.StartTime,
            command.EndTime);

        await _repository.AddAsync(visit);

        await _repository.SaveChangesAsync(); 

        return visit.Id;
    }
}