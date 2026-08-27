using FluentAssertions;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ProductHub.IntegrationTests.Products
{
    public sealed class ProductPaginationTests
     : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ProductPaginationTests(
            ProductHubWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData(1, 5)]
        [InlineData(1, 10)]
        [InlineData(2, 10)]
        public async Task GetProducts_ShouldSupportPagination(
            int pageNumber,
            int pageSize)
        {
            // Act
            var response =
                await _client.GetAsync(
                    $"/api/products?pageNumber={pageNumber}&pageSize={pageSize}");

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetProducts_WithInvalidPageNumber_ShouldReturnBadRequest()
        {
            var response =
                await _client.GetAsync(
                    "/api/products?pageNumber=0&pageSize=10");

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }
        [Fact]
        public async Task GetProducts_WithPageSizeAboveMaximum_ShouldReturnBadRequest()
        {
            var response =
                await _client.GetAsync(
                    "/api/products?pageNumber=1&pageSize=1000");

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }
    }
}
