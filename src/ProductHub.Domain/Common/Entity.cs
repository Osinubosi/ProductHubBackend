using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Domain.Common
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; }

        public DateTime CreatedAt { get; protected set; }

        public DateTime? UpdatedAt { get; protected set; }
    }
}
