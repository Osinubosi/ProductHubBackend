using ProductHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Domain.Entities
{
    public sealed class Product : Entity
    {
        public string Name { get; private set; }
        public string NormalizedName { get; set; }

        public string Description { get; private set; }

        public string Colour { get; private set; }

        public decimal Price { get; private set; }
        public int Quantity { get; set; }

        private Product()
        {
            Name = string.Empty;
            Description = string.Empty;
            Colour = string.Empty;
        }

        // Convenience overload for callers/tests that don't specify quantity
        public static Product Create(
            string name,
            string description,
            string colour,
            decimal price)
        {
            return Create(name, description, colour, price, 1);
        }

        private Product(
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
            CreatedAt = DateTime.UtcNow;
        }


        public static Product Create(
            string name,
            string description,
            string colour,
            decimal price,
            int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Product name is required.",
                    nameof(name));

            if (string.IsNullOrWhiteSpace(colour))
                throw new ArgumentException(
                    "Product colour is required.",
                    nameof(colour));

            if (price <= 0)
                throw new ArgumentException(
                    "Product price must be greater than zero.",
                    nameof(price));

            if(quantity <= 0)
                throw new ArgumentException(
                    "Product quantity must be greater than zero.",
                    nameof(quantity));

            return new Product(
                Guid.NewGuid(),
                name.Trim(),
                description?.Trim() ?? string.Empty,
                colour.Trim(),
                price,
                quantity);
        }

        public void Update(
            string name,
            string description,
            string colour,
            decimal price,
            int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Product name is required.",
                    nameof(name));

            if (string.IsNullOrWhiteSpace(colour))
                throw new ArgumentException(
                    "Product colour is required.",
                    nameof(colour));

            if (price <= 0)
                throw new ArgumentException(
                    "Product price must be greater than zero.",
                    nameof(price));

            if (quantity <= 0)
                throw new ArgumentException(
                    "Product quantity must be greater than zero.",
                    nameof(quantity));

            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
            Colour = colour.Trim();
            Price = price;
            Quantity = quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
