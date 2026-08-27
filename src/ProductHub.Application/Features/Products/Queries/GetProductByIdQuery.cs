using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Products;
using System;

namespace ProductHub.Application.Features.Products.Queries
{
    public sealed record GetProductByIdQuery(Guid Id) : ICommand<ProductResponse>;
}
