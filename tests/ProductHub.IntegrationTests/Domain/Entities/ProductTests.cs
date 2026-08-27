using FluentAssertions;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.IntegrationTests.Domain.Entities
{
    public class ProductTests
    {
        [Fact]
        public void Create_Should_Create_Product()
        {
            // Arrange
            var name = "iPhone 16";
            var description = "Apple smartphone";
            var price = 1200m;
            var colour = "Black";

            // Act
            var product = Product.Create(
                name,
                description,
                colour,
                price);

            // Assert
            product.Should().NotBeNull();
            product.Name.Should().Be(name);
            product.Description.Should().Be(description);
            product.Price.Should().Be(price);
            product.Colour.Should().Be(colour);
        }

        [Fact]
        public void Create_Should_Generate_Id()
        {
            // Act
            var product = Product.Create(
                "iPhone",
                "Phone",
                "Black",
                1000m);

            // Assert
            product.Id.Should().NotBeEmpty();
        }

        [Fact]
        public void Create_Should_Set_CreatedAt()
        {
            // Act
            var product = Product.Create(
                "iPhone",
                "Phone",
                "Black",
                1000m);

            // Assert
            product.CreatedAt.Should().NotBe(default);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_Should_Reject_Empty_Name(
            string name)
        {
            // Act
            var action = () => Product.Create(
                name,
                "Phone",
                "Black",
                1000m);

            // Assert
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Create_Should_Reject_Negative_Price()
        {
            // Act
            var action = () => Product.Create(
                "iPhone",
                "Phone",
                "Black",
                -1000m);

            // Assert
            action.Should().Throw<ArgumentException>();
        }
    }
}
