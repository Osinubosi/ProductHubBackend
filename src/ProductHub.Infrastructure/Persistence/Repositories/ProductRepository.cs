using Microsoft.EntityFrameworkCore;
using ProductHub.Application.Abstractions.Persistence;
using ProductHub.Contracts.Common;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure.Persistence.Repositories
{
    public sealed class ProductRepository : IProductRepository
    {
        private readonly ProductHubDbContext _context;

        public ProductRepository(
            ProductHubDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .AnyAsync(x => x.NormalizedName.ToLower() == name.ToLower(), cancellationToken);
        }

        public async Task AddAsync(
            Product product,
            CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(
                product,
                cancellationToken);

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync(
            string? colour,
            CancellationToken cancellationToken)
        {
            IQueryable<Product> query =
                _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(colour))
            {
                query = query.Where(
                    x => x.Colour == colour);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResult<Product>> GetPagedAsync(
       string? colour,
       int pageNumber,
       int pageSize,
       CancellationToken cancellationToken)
        {
            IQueryable<Product> query =
                _context.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(colour))
            {
                query = query.Where(
                    x => x.Colour.ToLower() == colour.ToLower());
            }

            var totalCount = await query.CountAsync(
                cancellationToken);

            var products = await query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PaginationResult<Product>(
                products,
                pageNumber,
                pageSize,
                totalCount);
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task UpdateAsync(Product product, CancellationToken cancellationToken)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
