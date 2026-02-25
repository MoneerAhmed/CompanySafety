using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySafety.Domain.Entities
{
    public class MaterialIssue
    {
        public Guid Id { get; private set; }
        public Guid ProjectId { get; private set; }
        public string MaterialName { get; private set; }
        public int Quantity { get; private set; }
        public DateTime IssueDate { get; private set; }

        private MaterialIssue() { }

        public MaterialIssue(Guid projectId, string materialName, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            Id = Guid.NewGuid();
            ProjectId = projectId;
            MaterialName = materialName;
            Quantity = quantity;
            IssueDate = DateTime.UtcNow;
        }
    }
}
