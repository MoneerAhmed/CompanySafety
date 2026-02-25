using CompanySafety.Application.Interfaces;
using CompanySafety.Domain.Entities;

namespace CompanySafety.Application.Features.MaintenanceVisits;

    public class CancelMaintenanceVisitHandler
{
    private readonly IMaintenanceVisitRepository _repository;

    public CancelMaintenanceVisitHandler(IMaintenanceVisitRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(CancelMaintenanceVisitCommand command)
    {
        var visit = await _repository.GetByIdAsync(command.VisitId);

        if (visit == null)
            throw new Exception("Visit not found");

        if (visit.StartTime <= DateTime.UtcNow)
            throw new Exception("Cannot cancel a started visit");

        visit.Cancel();

        Console.WriteLine("Before Save");
        await _repository.SaveChangesAsync();
        Console.WriteLine("After Save");
    }

}
