using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Domain.Entities
{
    public sealed class ApplicationRole
     : IdentityRole<Guid>
    {
        public ApplicationRole()
        {
        }

        public ApplicationRole(
            string name)
            : base(name)
        {
        }
    }
}
