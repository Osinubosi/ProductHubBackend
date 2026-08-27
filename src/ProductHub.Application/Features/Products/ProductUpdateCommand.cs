using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Products;
using System;

namespace ProductHub.Application.Features.Products
{
    public sealed record ProductUpdateCommand(
        Guid Id,
        string Name,
        string Description,
        string Colour,
        decimal Price,
        int Quantity) : ICommand<ProductHub.Contracts.Products.ProductResponse>;
}
