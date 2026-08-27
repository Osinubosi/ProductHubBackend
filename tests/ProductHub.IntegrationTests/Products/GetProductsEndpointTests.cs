using FluentAssertions;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ProductHub.IntegrationTests.Products
{
    public sealed class GetProductsEndpointTests
    : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public GetProductsEndpointTests(
            ProductHubWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetProducts_ShouldReturnOk()
        {
            // Act
            var response =
                await _client.GetAsync(
                    "/api/products");

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetProducts_ShouldReturnJson()
        {
            var response =
                await _client.GetAsync(
                    "/api/products");

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            response.Content.Headers.ContentType!
                .MediaType
                .Should()
                .Be("application/json");
        }


    }
}
