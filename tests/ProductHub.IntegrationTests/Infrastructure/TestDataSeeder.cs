using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.IntegrationTests.Infrastructure
{
    public static class TestDataSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services)
        {
            var userManager =
                services.GetRequiredService<
                    UserManager<ApplicationUser>>();

            const string email =
                "admin@producthub.com";

            const string password =
                "Password123!";

            var existingUser =
                await userManager.FindByEmailAsync(email);

            if (existingUser is not null)
            {
                return;
            }

            var user = new ApplicationUser
            {
                FirstName = "John",
                LastName = "Doe",
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result =
                await userManager.CreateAsync(
                    user,
                    password);

            if (!result.Succeeded)
            {
                var errors =
                    string.Join(
                        Environment.NewLine,
                        result.Errors.Select(
                            x =>
                                $"{x.Code}: {x.Description}"));

                throw new InvalidOperationException(
                    $"Unable to create test user:{Environment.NewLine}{errors}");
            }
        }
    }
}
