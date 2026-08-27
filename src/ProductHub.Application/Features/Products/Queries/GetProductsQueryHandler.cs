using ProductHub.Application.Abstractions.Messages;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;

namespace ProductHub.Application.Features.Products.Queries
{
    public sealed class GetProductsQueryHandler : ICommandHandler<GetProductsQuery, PaginationResponse<ProductResponse>>
    {
        private readonly IProductService _productService;

        public GetProductsQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<Result<PaginationResponse<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.PageNumber.HasValue || request.PageSize.HasValue)
                {
                    var pn = request.PageNumber.GetValueOrDefault(1);
                    var ps = request.PageSize.GetValueOrDefault(20);

                    var paged = await _productService.GetPagedAsync(request.Colour, pn, ps, cancellationToken);
                    return Result<PaginationResponse<ProductResponse>>.Success(paged);
                }

                var products = await _productService.GetAllAsync(request.Colour, cancellationToken);

                var response = new PaginationResponse<ProductResponse>(
                    products.ToList(),
                    1,
                    products.Count,
                    products.Count,
                    1,
                    false,
                    false);

                return Result<PaginationResponse<ProductResponse>>.Success(response);
            }
            catch (Exception ex)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, ex.Message);
                return Result<PaginationResponse<ProductResponse>>.Failure(error);
            }
        }
    }
}
