using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;

namespace ProductHub.Application.Features.Products.Queries
{
    public sealed record GetProductsQuery(
        string? Colour,
        int? PageNumber,
        int? PageSize
    ) : ICommand<PaginationResponse<ProductResponse>>;
}
