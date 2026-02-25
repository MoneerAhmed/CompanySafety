using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySafety.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public string Role { get; private set; } 

        private User() { }

        public User(string fullName, string role)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Role = role;
        }
    }
}
