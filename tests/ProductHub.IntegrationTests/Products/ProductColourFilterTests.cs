using FluentAssertions;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace ProductHub.IntegrationTests.Products
{
    public sealed class ProductColourFilterTests
     : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ProductColourFilterTests(
            ProductHubWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetProducts_ByColour_ShouldReturnMatchingProducts()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var colour = $"Black-{Guid.NewGuid():N}";

            await _client.PostAsJsonAsync(
                "/api/products",
                new
                {
                    name = $"Black Product {Guid.NewGuid():N}",
                    description = "Black product",
                    price = 100m,
                    colour
                });

            await _client.PostAsJsonAsync(
                "/api/products",
                new
                {
                    name = $"White Product {Guid.NewGuid():N}",
                    description = "White product",
                    price = 200m,
                    colour = "White"
                });

            // Act
            var response =
                await _client.GetAsync(
                    $"/api/products?colour={Uri.EscapeDataString(colour)}");

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var body =
                await response.Content
                    .ReadAsStringAsync();

            body.Should().Contain(colour);
        }

        [Fact]
        public async Task GetProducts_ByColour_ShouldNotReturnOtherColours()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var uniqueColour =
                $"Green-{Guid.NewGuid():N}";

            var greenName =
                $"Green Product {Guid.NewGuid():N}";

            var redName =
                $"Red Product {Guid.NewGuid():N}";

            await _client.PostAsJsonAsync(
                "/api/products",
                new
                {
                    name = greenName,
                    description = "Green",
                    price = 100m,
                    colour = uniqueColour
                });

            await _client.PostAsJsonAsync(
                "/api/products",
                new
                {
                    name = redName,
                    description = "Red",
                    price = 200m,
                    colour = "Red"
                });

            // Act
            var response =
                await _client.GetAsync(
                    $"/api/products?colour={Uri.EscapeDataString(uniqueColour)}");

            // Assert
            var body =
                await response.Content
                    .ReadAsStringAsync();

            body.Should().Contain(greenName);
            body.Should().NotContain(redName);
        }
    }
}
