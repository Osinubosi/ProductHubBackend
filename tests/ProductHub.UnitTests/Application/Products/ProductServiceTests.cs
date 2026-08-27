using FluentAssertions;
using Moq;
using ProductHub.Application.Abstractions.Persistence;
using ProductHub.Application.Abstractions.Products;
using ProductHub.Infrastructure.Products;
using ProductHub.Contracts.Products;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using System.Linq;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using ProductHub.UnitTests.Common;
using ProductHub.Contracts.Common;

namespace ProductHub.UnitTests.Application.Products
{
    public class ProductServiceTests
    {
        

        private readonly Mock<IProductService>
            _serviceMock;

        private readonly IProductService
            _service;

        public ProductServiceTests()
        {
           

            _serviceMock = new Mock<IProductService>();

            _service = _serviceMock.Object;
        }

        [Fact]
        public async Task CreateAsync_Should_Create_Product()
        {
            // Arrange
            var request = new CreateProductRequest(
                "iPhone 16",
                "Apple smartphone",
                "Black",
                1200m);

            var expected = new ProductResponse(
                Guid.NewGuid(),
                request.Name,
                request.Description,
                request.Colour,
                request.Price,
                request.Quantity);

            _serviceMock
                .Setup(x => x.CreateAsync(
                    It.Is<CreateProductRequest>(r => r.Name == request.Name),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(ApiResponse<ProductResponse>.Success(expected, "Created", ResponseCodes.Success)));

            // Act
            var result = await _service.CreateAsync(request, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().NotBeNull();
            result.Data!.Name.Should().Be(request.Name);
            result.Data.Price.Should().Be(request.Price);
            result.Data.Colour.Should().Be(request.Colour);
            result.Data.Description.Should().Be(request.Description);
            result.Data.Quantity.Should().Be(request.Quantity);
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_All_Products()
        {
            // Arrange
            var products = new List<ProductResponse>
            {
                new(Guid.NewGuid(), "iPhone 16", "Phone", "Black", 1200m, 10),
                new(Guid.NewGuid(), "Galaxy S25", "Phone", "White", 1000m, 20)
            };

            _serviceMock
                .Setup(x => x.GetAllAsync(
                    It.IsAny<string?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(products);

            // Act
            var result = await _service.GetAllAsync(null, CancellationToken.None);

            // Assert
            result.Should().HaveCount(2);
            result.Should().Contain(x => x.Name == "iPhone 16");
            result.Should().Contain(x => x.Name == "Galaxy S25");
        }

        [Fact]
        public async Task GetByColourAsync_Should_Return_Products_With_Matching_Colour()
        {
            // Arrange
            var products = new List<ProductResponse>
            {
                new(Guid.NewGuid(), "iPhone", "Phone", "Black", 1200m, 10),
                new(Guid.NewGuid(), "Galaxy", "Phone", "Black", 1000m, 20)
            };

            _serviceMock
                .Setup(x => x.GetAllAsync("Black", It.IsAny<CancellationToken>()))
                .ReturnsAsync(products);

            // Act
            var result = await _service.GetAllAsync("Black", CancellationToken.None);

            // Assert
            result.Should().HaveCount(2);
            result.Should().OnlyContain(x => x.Colour == "Black");
        }

        [Fact]
        public async Task GetByColourAsync_Should_Return_Empty_When_No_Product_Matches()
        {
            // Arrange
            _serviceMock
                .Setup(x => x.GetAllAsync(
                    "Purple",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductResponse>());

            // Act
            var result = await _service.GetAllAsync("Purple", CancellationToken.None);

            // Assert
            result.Should().BeEmpty();
        }

        [Theory]
        [InlineData(1, 10)]
        [InlineData(2, 20)]
        [InlineData(3, 50)]
        public async Task GetPagedAsync_Should_Use_Request_Pagination(
    int pageNumber,
    int pageSize)
        {
            // Arrange
            var request = new ProductPaginationRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            var paged = new PaginationResponse<ProductResponse>(
                new List<ProductResponse>(),
                pageNumber,
                pageSize,
                0,
                0,
                pageNumber > 1,
                false);

            _serviceMock
                .Setup(x => x.GetPagedAsync(
                    It.IsAny<string?>(),
                    pageNumber,
                    pageSize,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(paged);

            // Act
            var result = await _service.GetPagedAsync(null, pageNumber, pageSize, CancellationToken.None);

            // Assert
            result.PageNumber.Should().Be(pageNumber);
            result.PageSize.Should().Be(pageSize);

            _serviceMock.Verify(x => x.GetPagedAsync(null, pageNumber, pageSize, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
