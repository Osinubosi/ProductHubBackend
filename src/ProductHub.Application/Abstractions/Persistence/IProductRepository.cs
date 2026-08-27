using ProductHub.Contracts.Common;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Persistence
{
    public interface IProductRepository
    {
        Task AddAsync(
       Product product,
       CancellationToken cancellationToken);

        Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<Product>> GetAllAsync(
            string? colour,
            CancellationToken cancellationToken);

       Task<PaginationResult<Product>> GetPagedAsync(
       string? colour,
       int pageNumber,
       int pageSize,
       CancellationToken cancellationToken);

        Task UpdateAsync(
            Product product,
            CancellationToken cancellationToken);

        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}
