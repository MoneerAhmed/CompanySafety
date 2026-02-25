using CompanySafety.Application.Features.MaintenanceVisits;
using CompanySafety.Application.Interfaces;
using CompanySafety.Domain.Entities;

public class RescheduleMaintenanceVisitHandler
{
    private readonly IMaintenanceVisitRepository _repository;

    public RescheduleMaintenanceVisitHandler(IMaintenanceVisitRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(RescheduleMaintenanceVisitCommand command)
    {
        var visit = await _repository.GetByIdAsync(command.VisitId);

        if (visit == null)
            throw new Exception("Visit not found");

      
        var hasConflict = await _repository.HasConflictAsync(
            visit.ProjectManagerId,
            command.NewStart,
            command.NewEnd);

        if (hasConflict)
            throw new Exception("Schedule conflict detected");

    
        visit.Reschedule(command.NewStart, command.NewEnd);

        await _repository.SaveChangesAsync();
    }
}