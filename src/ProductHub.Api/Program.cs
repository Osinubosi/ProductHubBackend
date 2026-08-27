using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ProductHub.Api.Endpoints;
using ProductHub.Api.Middleware;
using ProductHub.Api.OpenApi;
using ProductHub.Application;
using ProductHub.Application.Common;
using ProductHub.Application.Abstractions.Services;
using ProductHub.Domain.Entities;
using ProductHub.Infrastructure;
using ProductHub.Infrastructure.Authentication;
using ProductHub.Infrastructure.Persistence;
using ProductHub.Infrastructure.Security;
using Scalar.AspNetCore;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// Serilog
// ============================================================

builder.Host.UseSerilog(
    (context, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(
                context.Configuration)
            .Enrich.FromLogContext()
            .Enrich.WithProperty(
                "Application",
                "ProductHub.Api")
            .Enrich.WithProperty(
                "Environment",
                context.HostingEnvironment.EnvironmentName);
    });

// ============================================================
// Configuration
// ============================================================

var configuration =
    builder.Configuration;

// ============================================================
// JWT Configuration
// ============================================================

var jwtOptions =
    configuration
        .GetSection(JwtOptions.SectionName)
        .Get<JwtOptions>();

if (jwtOptions is null)
{
    throw new InvalidOperationException(
        "JWT configuration is missing.");
}

if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
{
    throw new InvalidOperationException(
        "JWT:SecretKey is missing or empty.");
}

if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
{
    throw new InvalidOperationException(
        "JWT:Issuer is missing or empty.");
}

if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
{
    throw new InvalidOperationException(
        "JWT:Audience is missing or empty.");
}

// ============================================================
// Identity
// ============================================================

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<ProductHubDbContext>()
    .AddDefaultTokenProviders();

// ============================================================
// Application
// ============================================================

builder.Services.AddApplication();

// ============================================================
// Infrastructure
// ============================================================

builder.Services.AddInfrastructure(
    configuration);

// ============================================================
// HTTP Context
// ============================================================

builder.Services.AddHttpContextAccessor();

// ============================================================
// Token Blacklist
// ============================================================

builder.Services.AddScoped<
    ITokenBlacklistService,
    RedisTokenBlacklistService>();

// ============================================================
// Authentication
// ============================================================

builder.Services
    .AddAuthentication(
        options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
    .AddJwtBearer(
        options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ClockSkew =
                        TimeSpan.Zero,

                    ValidIssuer =
                        jwtOptions.Issuer,

                    ValidAudience =
                        jwtOptions.Audience,

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(
                                jwtOptions.SecretKey))
                };

            options.Events =
                new JwtBearerEvents
                {
                    OnAuthenticationFailed =
                        context =>
                        {
                            Log.Error(
                                context.Exception,
                                "JWT authentication failed.");

                            return Task.CompletedTask;
                        },

                    OnTokenValidated =
                        async context =>
                        {
                            var blacklist =
                                context.HttpContext
                                    .RequestServices
                                    .GetRequiredService<
                                        ITokenBlacklistService>();

                            var jti =
                                context.Principal?
                                    .FindFirst(
                                        JwtRegisteredClaimNames.Jti)?
                                    .Value;

                            if (string.IsNullOrWhiteSpace(jti))
                            {
                                context.Fail(
                                    "Invalid token.");

                                return;
                            }

                            if (await blacklist
                                .IsBlacklistedAsync(jti))
                            {
                                context.Fail(
                                    "Token has been revoked.");
                            }
                        }
                };
        });

// ============================================================
// Authorization
// ============================================================

builder.Services.AddAuthorization(
    options =>
    {
        options.AddPolicy(
            Policies.AdminOnly,
            policy =>
                policy.RequireRole(
                    Roles.Admin));
    });

// ============================================================
// OpenAPI
// ============================================================

builder.Services.AddOpenApi(
    options =>
    {
        options.AddDocumentTransformer<
            BearerSecuritySchemeTransformer>();
    });

// ============================================================
// Health Checks
// ============================================================

builder.Services.AddHealthChecks();

// ============================================================
// CORS
// ============================================================

builder.Services.AddCors(
    options =>
    {
        options.AddPolicy(
            "Frontend",
            policy =>
            {
                policy
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowAnyOrigin();
            });
    });

// ============================================================
// Build Application
// ============================================================

var app =
    builder.Build();

// ============================================================
// Database Migration
// ============================================================

if (
    app.Environment.IsDevelopment() ||
    app.Environment.IsEnvironment("Testing"))
{
    await app.Services
        .ApplyDatabaseMigrationsAsync();
}

// ============================================================
// OpenAPI / Scalar
// ============================================================

if (
    app.Environment.IsDevelopment() ||
    app.Environment.IsEnvironment("Testing"))
{
    app.MapOpenApi();

    app.MapScalarApiReference(
        options =>
        {
            options
                .WithTitle("ProductHub API")
                .WithDefaultHttpClient(
                    ScalarTarget.CSharp,
                    ScalarClient.HttpClient)
                .WithOpenApiRoutePattern(
                    "/openapi/{documentName}.json");
        });
}

// ============================================================
// Middleware
// ============================================================

app.UseProductHubMiddleware();

// ============================================================
// CORS
// ============================================================

app.UseCors("Frontend");

// ============================================================
// Authentication
// ============================================================

app.UseAuthentication();

// ============================================================
// Authorization
// ============================================================

app.UseAuthorization();

// ============================================================
// Health
// ============================================================

app.MapHealthChecks(
        "/health/live")
    .AllowAnonymous();

app.MapHealthEndpoints();

// ============================================================
// Authentication Endpoints
// ============================================================

app.MapAuthenticationEndpoints();

// ============================================================
// Product Endpoints
// ============================================================

app.MapProductEndpoints();

// ============================================================
// Start Application
// ============================================================

try
{
    Log.Information(
        "Starting ProductHub API");

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(
        exception,
        "ProductHub API terminated unexpectedly");

    throw;
}
finally
{
    Log.CloseAndFlush();
}

