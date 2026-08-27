using FluentAssertions;
using Moq;
using ProductHub.Application.Features.Products;
using ProductHub.Contracts.Products;
using ProductHub.Contracts.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ProductHub.UnitTests.Application.Products
{
    public sealed class ProductUpdateCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenUpdateSucceeds_ReturnsSuccess()
        {
            var service = new Mock<ProductHub.Application.Abstractions.Products.IProductService>();

            var productResponse = new ProductResponse(Guid.NewGuid(), "Phone", "Desc", "Black", 100m, 5);

            service.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UpdateProductRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ApiResponse<ProductResponse>.Success(productResponse, "Updated", ResponseCodes.Success));

            var handler = new ProductUpdateCommandHandler(service.Object);

            var command = new ProductUpdateCommand(productResponse.Id, "Phone", "Desc", "Black", 100m, 5);

            var result = await handler.Handle(command, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().NotBeNull();
            result.Value!.Id.Should().Be(productResponse.Id);
        }

        [Fact]
        public async Task Handle_WhenConflict_ReturnsFailure()
        {
            var service = new Mock<ProductHub.Application.Abstractions.Products.IProductService>();

            service.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UpdateProductRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ApiResponse<ProductResponse>.Failure(ResponseCodes.Conflict, "Conflict"));

            var handler = new ProductUpdateCommandHandler(service.Object);

            var command = new ProductUpdateCommand(Guid.NewGuid(), "Phone", "Desc", "Black", 100m, 5);

            var result = await handler.Handle(command, CancellationToken.None);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be(ResponseCodes.Conflict);
        }
    }
}
