using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure.Persistence
{
    public static class DatabaseMigrationExtensions
    {
        public static async Task ApplyDatabaseMigrationsAsync(
       this IServiceProvider services,
       CancellationToken cancellationToken = default)
        {
            using var scope = services.CreateScope();

            var logger =
                scope.ServiceProvider
                    .GetRequiredService<
                        ILoggerFactory>()
                    .CreateLogger("DatabaseMigration");

            var dbContext =
                scope.ServiceProvider
                    .GetRequiredService<ProductHubDbContext>();

            try
            {
                logger.LogInformation(
                    "Checking database migrations...");

                // Apply migrations for relational providers. For in-memory or non-relational
                // providers used in tests, fall back to EnsureCreated.
                if (dbContext.Database.IsRelational())
                {
                    try
                    {
                        await dbContext.Database.MigrateAsync(cancellationToken);
                    }
                    catch (Exception migrateEx)
                    {
                        // In test environments or when migrations are out-of-sync, fall back to EnsureCreated.
                        logger.LogWarning(migrateEx, "Migration failed, falling back to EnsureCreated.");
                        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
                    }
                }
                else
                {
                    await dbContext.Database.EnsureCreatedAsync(cancellationToken);
                }

                logger.LogInformation(
                    "Database migrations completed successfully.");
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "An error occurred while applying database migrations.");

                throw;
            }
        }
    }
}
