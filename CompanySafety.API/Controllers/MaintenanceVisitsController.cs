using Microsoft.AspNetCore.Mvc;
using CompanySafety.Application.Features.MaintenanceVisits;
using CompanySafety.Application.Interfaces;

namespace CompanySafety.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceVisitsController : ControllerBase
{
    private readonly IMaintenanceVisitRepository _repository;

    public MaintenanceVisitsController(IMaintenanceVisitRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMaintenanceVisitCommand command)
    {
        var handler = new CreateMaintenanceVisitHandler(_repository);

        var id = await handler.Handle(command);

        return Ok(id);
    }
}