using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySafety.Application.Features.MaintenanceVisits
{
    public record RescheduleMaintenanceVisitCommand(
      Guid VisitId,
      DateTime NewStart,
      DateTime NewEnd
  );
}
