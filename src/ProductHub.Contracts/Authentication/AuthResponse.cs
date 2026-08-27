using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Authentication
{
    public sealed record AuthResponse(
     Guid UserId,
     string Email,
     string AccessToken,
     DateTime ExpiresAt);
}
