using FluentAssertions;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ProductHub.IntegrationTests.Products
{
    public sealed class UpdateProductEndpointTests : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public UpdateProductEndpointTests(ProductHubWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task UpdateProduct_WithValidRequest_ShouldReturnOk()
        {
            // Arrange - authenticate
            await AuthenticationTestHelper.AuthenticateAsAdminAsync(_client);

            var createRequest = new
            {
                name = $"ToUpdate {Guid.NewGuid():N}",
                description = "Initial",
                price = 100m,
                colour = "Black"
            };

            var createResponse = await _client.PostAsJsonAsync("/api/products", createRequest);
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();
            created.Should().NotBeNull();
            var id = created!.Data!.Id;

            var updateRequest = new
            {
                name = "Updated Name",
                description = "Updated",
                price = 150m,
                colour = "White",
                quantity = 2
            };

            // Act
            var response = await _client.PutAsJsonAsync($"/api/products/{id}", updateRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var updated = await response.Content.ReadFromJsonAsync<ApiResponse<ProductResponse>>();
            updated.Should().NotBeNull();
            updated!.Data!.Name.Should().Be(updateRequest.name);
            updated.Data.Price.Should().Be(updateRequest.price);
            updated.Data.Colour.Should().Be(updateRequest.colour);
            updated.Data.Quantity.Should().Be(updateRequest.quantity);
        }
    }
}
