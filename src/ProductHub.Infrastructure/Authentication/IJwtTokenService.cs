using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure.Authentication
{
    public interface IJwtTokenService
    {
        string GenerateToken(
       Guid userId,
       string email,
       IEnumerable<string> roles,
       DateTime expiresAt);
    }
}
