using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Products
{
    public interface IProductService
    {
        Task<ApiResponse<ProductResponse>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? colour, CancellationToken cancellationToken);
        Task<PaginationResponse<ProductResponse>> GetPagedAsync(string? colour, int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<ApiResponse<ProductResponse>> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken);
    }
}
