using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySafety.Domain.Entities
{

    public class Project
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public Guid ContractId { get; private set; }
        public Guid ProjectManagerId { get; private set; }

        private Project() { }

        public Project(string name, Guid contractId, Guid projectManagerId)
        {
            Id = Guid.NewGuid();
            Name = name;
            ContractId = contractId;
            ProjectManagerId = projectManagerId;
        }
    }
}
