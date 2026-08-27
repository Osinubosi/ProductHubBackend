using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Services
{
    public interface ITokenBlacklistService
    {
        Task BlacklistAsync(string jti, TimeSpan ttl);

        Task<bool> IsBlacklistedAsync(string jti);
    }
}
