using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Products
{
    public sealed class ProductResponse
    {
        // Parameterless ctor for System.Text.Json deserialization
        public ProductResponse() { }

        public ProductResponse(
            Guid id,
            string name,
            string description,
            string colour,
            decimal price,
            int quantity)
        {
            Id = id;
            Name = name;
            Description = description;
            Colour = colour;
            Price = price;
            Quantity = quantity;
        }

        public Guid Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public string Description { get; init; } = string.Empty;

        public string Colour { get; init; } = string.Empty;

        public decimal Price { get; init; }

        public int Quantity { get; init; }
    }
}
