using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure.Persistence
{
    public sealed class ProductHubDbContext : IdentityDbContext<
        ApplicationUser,
        ApplicationRole,
        Guid>
    {
        public ProductHubDbContext(
         DbContextOptions<ProductHubDbContext> options)
         : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(
                typeof(ProductHubDbContext).Assembly);
        }
    }
}
