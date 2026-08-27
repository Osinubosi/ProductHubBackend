using ProductHub.Application.Abstractions.Messages;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;

namespace ProductHub.Application.Features.Products
{
    public sealed class ProductUpdateCommandHandler : ICommandHandler<ProductUpdateCommand, ProductResponse>
    {
        private readonly IProductService _productService;

        public ProductUpdateCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result<ProductResponse>> Handle(ProductUpdateCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updateRequest = new UpdateProductRequest(request.Name, request.Description, request.Colour, request.Price, request.Quantity);

                var response = await _productService.UpdateAsync(request.Id, updateRequest, cancellationToken);

                if (response is null)
                {
                    var error = new ApiError(ResponseCodes.InternalServerError, "Update failed.");
                    return Result<ProductResponse>.Failure(error);
                }

                if (response.Code == ResponseCodes.Conflict)
                {
                    var error = new ApiError(ResponseCodes.Conflict, response.Message ?? "Conflict");
                    return Result<ProductResponse>.Failure(error);
                }

                if (response.Code == ResponseCodes.NotFound)
                {
                    var error = new ApiError(ResponseCodes.NotFound, response.Message ?? "Not found");
                    return Result<ProductResponse>.Failure(error);
                }

                return Result<ProductResponse>.Success(response.Data!);
            }
            catch (Exception ex)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, ex.Message);
                return Result<ProductResponse>.Failure(error);
            }
        }
    }
}
