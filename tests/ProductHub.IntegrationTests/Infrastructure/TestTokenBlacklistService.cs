using ProductHub.Application.Abstractions.Services;
using System;
using System.Threading.Tasks;

namespace ProductHub.IntegrationTests.Infrastructure
{
    internal sealed class TestTokenBlacklistService : ITokenBlacklistService
    {
        public Task BlacklistAsync(string jti, TimeSpan ttl)
        {
            return Task.CompletedTask;
        }

        public Task<bool> IsBlacklistedAsync(string jti)
        {
            return Task.FromResult(false);
        }
    }
}
