using ProductHub.Application.Abstractions.Messages;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using System;

namespace ProductHub.Application.Features.Products.Queries
{
    public sealed class GetProductByIdQueryHandler : ICommandHandler<GetProductByIdQuery, ProductResponse>
    {
        private readonly IProductService _productService;

        public GetProductByIdQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productService.GetByIdAsync(request.Id, cancellationToken);

                if (product is null)
                {
                    var error = new ApiError(ResponseCodes.NotFound, "Product not found.");
                    return Result<ProductResponse>.Failure(error);
                }

                return Result<ProductResponse>.Success(product);
            }
            catch (Exception ex)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, "Error Try again later.");
                return Result<ProductResponse>.Failure(error);
            }
        }
    }
}
