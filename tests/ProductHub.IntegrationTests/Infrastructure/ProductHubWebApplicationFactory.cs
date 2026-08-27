using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.IntegrationTests.Infrastructure
{
    public sealed class ProductHubWebApplicationFactory
     : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(
        IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration(
           (_, configuration) =>
           {
               configuration.AddInMemoryCollection(
                   new Dictionary<string, string?>
                   {
                       ["Jwt:SecretKey  "] =
                           "ProductHubDevelopmentSecretKey123456789",

                       ["Jwt:Issuer"] =
                           "ProductHub",

                       ["Jwt:Audience"] =
                           "ProductHub.Client",

                       ["Jwt:ExpirationMinutes"] =
                           "60",

                      
                   });
           });

            builder.ConfigureServices(
                services =>
                {
                    // Test service configuration
                    // Replace token blacklist with a no-op implementation to avoid Redis dependency in tests
                    services.AddSingleton<ProductHub.Application.Abstractions.Services.ITokenBlacklistService, TestTokenBlacklistService>();
                });
        }


        public async Task InitializeDatabaseAsync()
        {
            using var scope =
                Services.CreateScope();

            await TestDataSeeder.SeedAsync(
                scope.ServiceProvider);
        }
    }
}
