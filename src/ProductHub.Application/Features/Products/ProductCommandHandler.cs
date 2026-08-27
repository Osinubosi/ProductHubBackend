using ProductHub.Application.Abstractions.Messages;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Products
{
    public sealed class ProductCommandHandler : ICommandHandler<ProductCommand, ProductResponse>
    {
        private readonly IProductService _productService;

        public ProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result<ProductResponse>> Handle(ProductCommand request, CancellationToken cancellationToken)
        {
            var createProductRequest = new CreateProductRequest
            (
                Name: request.Name,
                Description: request.Description,
                Colour: request.Colour,
                Price: request.Price,
                Quantity: request.Quantity
            );
            var response = await _productService.CreateAsync(createProductRequest, cancellationToken);

            if (response is null)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, "Unable to create product.");
                return Result<ProductResponse>.Failure(error);
            }

            if (response.Code == ResponseCodes.Conflict)
            {
                var error = new ApiError(ResponseCodes.Conflict, response.Message ?? $"Product with Name {request.Name} already exist");
                return Result<ProductResponse>.Failure(error);
            }

            if (response.Code == ResponseCodes.InternalServerError)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, response.Message ?? "Internal server error");
                return Result<ProductResponse>.Failure(error);
            }

            if (response.Data is null)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, "Product creation returned no data.");
                return Result<ProductResponse>.Failure(error);
            }

            return Result<ProductResponse>.Success(response.Data);


        }
    }
}
