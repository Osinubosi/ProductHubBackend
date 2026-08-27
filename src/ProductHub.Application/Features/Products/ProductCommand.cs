using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Products
{
    public  record ProductCommand
    (
     string Name,
     string Description,
     string Colour,
     decimal Price,
     int Quantity
    ):ICommand<ProductResponse>;
}
