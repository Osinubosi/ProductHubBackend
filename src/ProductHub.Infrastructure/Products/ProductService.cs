using ProductHub.Application.Abstractions.Persistence;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;

namespace ProductHub.Infrastructure.Products
{
    public sealed class ProductService : IProductService
    {
        private const int DefaultPageNumber = 1;
        private const int DefaultPageSize = 20;
        private const int MaxPageSize = 100;
        private readonly IProductRepository _productRepository;

        public ProductService(
            IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        private static string NormalizeProductName(string name)
        {
            return Regex.Replace(
                name.Trim(),
                @"\s+",
                "");
        }

        public async Task<ApiResponse<ProductResponse>> CreateAsync(
            CreateProductRequest request,
            CancellationToken cancellationToken)

        {

            var normalizedProductName = NormalizeProductName(request.Name);
            // Check if a product with the same name already exists
            if (await _productRepository.ExistsByNameAsync(normalizedProductName, cancellationToken))
            {
                return ApiResponse<ProductResponse>.Failure(
                    code: ResponseCodes.Conflict,
                    message: "A product with the same name already exists.");
            }

            var product = Product.Create(
                request.Name,
                request.Description,
                request.Colour,
                request.Price,
                request.Quantity);

            product.NormalizedName = normalizedProductName;

            await _productRepository.AddAsync(
                product,
                cancellationToken);

            var response = MapToResponse(product);

            return ApiResponse<ProductResponse>.Success(
                response,
                "Product created successfully",
                ResponseCodes.Success);
        }

        public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
            string? colour,
            CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(
                colour,
                cancellationToken);

            return products
                .Select(MapToResponse)
                .ToList();
        }

        private static ProductResponse MapToResponse(
            Product product)
        {
            return new ProductResponse(
                product.Id,
                product.Name,
                product.Description,
                product.Colour,
                product.Price,
                product.Quantity);
        }

        public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);

            if (product is null)
                return null;

            return MapToResponse(product);
        }

        public async Task<ApiResponse<ProductResponse>> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken)
        {
            var normalizedProductName = NormalizeProductName(request.Name);

            // Check for name conflict with other products
            if (await _productRepository.ExistsByNameAsync(normalizedProductName, cancellationToken))
            {
                // If a product with the normalized name exists, ensure it's the same product
                var existing = await _productRepository.GetAllAsync(null, cancellationToken);
                var conflict = existing.Any(p => p.NormalizedName.Equals(normalizedProductName, StringComparison.OrdinalIgnoreCase) && p.Id != id);
                if (conflict)
                {
                    return ApiResponse<ProductResponse>.Failure(ResponseCodes.Conflict, "A product with the same name already exists.");
                }
            }

            var product = await _productRepository.GetByIdAsync(id, cancellationToken);

            if (product is null)
                return ApiResponse<ProductResponse>.Failure(ResponseCodes.NotFound, "Product not found.");

            product.Update(request.Name, request.Description, request.Colour, request.Price, request.Quantity);
            product.NormalizedName = normalizedProductName;

            await _productRepository.UpdateAsync(product, cancellationToken);

            var response = MapToResponse(product);

            return ApiResponse<ProductResponse>.Success(response, "Product updated successfully", ResponseCodes.Success);
        }

       

        public async Task<PaginationResponse<ProductResponse>> GetPagedAsync(
        string? colour,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        {
            pageNumber = pageNumber < 1
                ? DefaultPageNumber
                : pageNumber;

            pageSize = pageSize < 1
                ? DefaultPageSize
                : Math.Min(pageSize, MaxPageSize);
            var result =
                await _productRepository.GetPagedAsync(
                    colour,
                    pageNumber,
                    pageSize,
                    cancellationToken);

            var totalPages =
                (int)Math.Ceiling(
                    result.TotalCount / (double)result.PageSize);

            var response = result.Items
                .Select(MapToResponse)
                .ToList();

            return new PaginationResponse<ProductResponse>(
                response,
                result.PageNumber,
                result.PageSize,
                result.TotalCount,
                totalPages,
                result.PageNumber > 1,
                result.PageNumber < totalPages);
        }

        
    }
}
