using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySafety.Domain.Entities
{
    public class MaintenanceVisit
    {
        public Guid Id { get; private set; }
        public Guid ProjectId { get; private set; }
        public Guid ProjectManagerId { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public bool IsCancelled { get; private set; }
        private MaintenanceVisit() { } 

        public MaintenanceVisit(Guid projectId, Guid managerId, DateTime startTime, DateTime endTime)
        {
            if (endTime <= startTime)
                throw new ArgumentException("End time must be after start time");

            Id = Guid.NewGuid();
            ProjectId = projectId;
            ProjectManagerId = managerId;
            StartTime = startTime;
            EndTime = endTime;
        }


        public void Cancel()
        {
            if (IsCancelled)
                throw new InvalidOperationException("Visit already cancelled");

            if (StartTime <= DateTime.UtcNow)
                throw new InvalidOperationException("Cannot cancel a started visit");

            IsCancelled = true;
        }
        public void Reschedule(DateTime newStart, DateTime newEnd)
        {
            if (IsCancelled)
                throw new InvalidOperationException("Cannot reschedule a cancelled visit");

            if (newEnd <= newStart)
                throw new ArgumentException("End time must be after start time");

            if (StartTime <= DateTime.UtcNow)
                throw new InvalidOperationException("Cannot reschedule a started visit");

            StartTime = newStart;
            EndTime = newEnd;
        }
        public bool ConflictsWith(DateTime start, DateTime end)
        {
            return start < EndTime && end > StartTime;
        }
    }
}
