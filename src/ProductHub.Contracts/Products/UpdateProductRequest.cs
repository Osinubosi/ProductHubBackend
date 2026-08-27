using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Products
{
    public sealed record UpdateProductRequest(
        string Name,
        string Description,
        string Colour,
        decimal Price,
        int Quantity = 1);
}
