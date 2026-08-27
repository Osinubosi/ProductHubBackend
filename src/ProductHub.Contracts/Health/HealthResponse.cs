using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Health
{
    public sealed record HealthResponse(
     string Status,
     DateTime Timestamp);   
}
