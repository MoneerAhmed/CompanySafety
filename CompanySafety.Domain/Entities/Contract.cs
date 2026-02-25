using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySafety.Domain.Entities
{
    public class Contract
    {
        public Guid Id { get; private set; }
        public string ContractNumber { get; private set; }
        public string ClientName { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        private Contract() { }

        public Contract(string contractNumber, string clientName, DateTime startDate, DateTime endDate)
        {
            if (endDate <= startDate)
                throw new ArgumentException("Contract end date must be after start date");

            Id = Guid.NewGuid();
            ContractNumber = contractNumber;
            ClientName = clientName;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
