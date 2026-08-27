using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Application.Abstractions.Persistence;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Domain.Entities;
using ProductHub.Infrastructure.Authentication;
using ProductHub.Infrastructure.Persistence;
using ProductHub.Infrastructure.Persistence.Repositories;
using ProductHub.Infrastructure.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // =====================================================
            // Database
            // =====================================================

            var connectionString =
                configuration.GetConnectionString(
                    "DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "DefaultConnection is not configured.");
            }

            services.AddDbContext<ProductHubDbContext>(
                options =>
                {
                    options.UseNpgsql(connectionString);
                });

            // =====================================================
            // Redis
            // =====================================================

            var redisConnection =
                configuration.GetConnectionString(
                    "Redis");

            if (string.IsNullOrWhiteSpace(redisConnection))
            {
                throw new InvalidOperationException(
                    "Redis connection string is not configured.");
            }

            services.AddStackExchangeRedisCache(
                options =>
                {
                    options.Configuration =
                        redisConnection;
                });

            // =====================================================
            // JWT
            // =====================================================

            services.Configure<JwtOptions>(
                configuration.GetSection(
                    JwtOptions.SectionName));

            // =====================================================
            // Identity
            // =====================================================

            services
                .AddIdentityCore<ApplicationUser>(
                    options =>
                    {
                        options.User.RequireUniqueEmail =
                            true;

                        options.Password.RequiredLength =
                            8;

                        options.Password.RequireDigit =
                            true;

                        options.Password.RequireUppercase =
                            true;

                        options.Password.RequireLowercase =
                            true;

                        options.Password
                            .RequireNonAlphanumeric = true;
                    })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ProductHubDbContext>()
                .AddDefaultTokenProviders();

            // =====================================================
            // Authentication
            // =====================================================

            services.AddScoped<
                IJwtTokenService,
                JwtTokenService>();

            services.AddScoped<
                IAuthenticationService,
                AuthenticationService>();

            // =====================================================
            // Repositories
            // =====================================================

            services.AddScoped<
                IProductRepository,
                ProductRepository>();

            services.AddScoped<
                IProductService,
                ProductService>();

            return services;
        }
    }
}
