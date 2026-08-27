using Microsoft.Extensions.Caching.Distributed;
using ProductHub.Application.Abstractions.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure.Security
{
    public sealed class RedisTokenBlacklistService : ITokenBlacklistService
    {
        private readonly IDistributedCache _cache;

        public RedisTokenBlacklistService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task BlacklistAsync(string jti, TimeSpan ttl)
        {
            await _cache.SetStringAsync(
           $"blacklist:{jti}",
           "true",
           new DistributedCacheEntryOptions
           {
               AbsoluteExpirationRelativeToNow = ttl
           });
        }


        public async Task<bool> IsBlacklistedAsync(string jti)
        {
            var result =
                await _cache.GetStringAsync($"blacklist:{jti}");

            return result != null;
        }
    }
}
