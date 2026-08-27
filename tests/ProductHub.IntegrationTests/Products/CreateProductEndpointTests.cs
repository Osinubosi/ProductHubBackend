using FluentAssertions;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace ProductHub.IntegrationTests.Products
{
    public sealed class CreateProductEndpointTests
      : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public CreateProductEndpointTests(
            ProductHubWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateProduct_WithValidRequest_ShouldReturnCreated()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var request = new
            {
                name = $"iPhone {Guid.NewGuid():N}",
                description = "Apple smartphone",
                price = 1200.00m,
                colour = "Black"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task CreateProduct_ShouldReturnCreatedProduct()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var request = new
            {
                name = $"Samsung Galaxy {Guid.NewGuid():N}",
                description = "Samsung smartphone",
                price = 1500.00m,
                colour = "White"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.Created);

            var result =
                await response.Content
                    .ReadFromJsonAsync<ApiResponse<ProductResponse>>();

            result.Should().NotBeNull();

            result!.Code.Should().Be("00");

            result.Data.Should().NotBeNull();

            result.Data!.Name.Should()
                .Be(request.name);

            result.Data.Description.Should()
                .Be(request.description);

            result.Data.Price.Should()
                .Be(request.price);

            result.Data.Colour.Should()
                .Be(request.colour);
        }

        [Fact]
        public async Task CreateProduct_WithoutAuthentication_ShouldReturnUnauthorized()
        {
            // Arrange
            var request = new
            {
                name = "Unauthorized Product",
                description = "Should not be created",
                price = 100m,
                colour = "Black"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task CreateProduct_WithEmptyName_ShouldReturnBadRequest()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var request = new
            {
                name = "",
                description = "Invalid product",
                price = 100m,
                colour = "Black"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateProduct_WithNegativePrice_ShouldReturnBadRequest()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var request = new
            {
                name = "Invalid Price Product",
                description = "Invalid price",
                price = -100m,
                colour = "Black"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreateProduct_WithEmptyColour_ShouldReturnBadRequest()
        {
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var request = new
            {
                name = "Colour Test Product",
                description = "Product",
                price = 100m,
                colour = ""
            };

            var response =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    request);

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CreatedProduct_ShouldBeAvailableFromGetProducts()
        {
            // Arrange
            await AuthenticationTestHelper
                .AuthenticateAsAdminAsync(_client);

            var productName =
                $"Persisted Product {Guid.NewGuid():N}";

            var createRequest = new
            {
                name = productName,
                description = "Persistence test",
                price = 500m,
                colour = "Blue"
            };

            // Create
            var createResponse =
                await _client.PostAsJsonAsync(
                    "/api/products",
                    createRequest);

            createResponse.StatusCode
                .Should()
                .Be(HttpStatusCode.Created);

            // Act
            var getResponse =
                await _client.GetAsync(
                    "/api/products");

            // Assert
            getResponse.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var body =
                await getResponse.Content
                    .ReadAsStringAsync();

            body.Should()
                .Contain(productName);
        }
    }
}
