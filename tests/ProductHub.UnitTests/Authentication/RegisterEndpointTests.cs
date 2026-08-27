using FluentAssertions;
using Moq;
using ProductHub.Api.Endpoints;
using Microsoft.AspNetCore.Http;
using MediatR;
using ProductHub.Application.Features.Authentication.Command.Signup;
using ProductHub.Contracts.Common;
using Microsoft.AspNetCore.Http.HttpResults;
using ProductHub.Contracts.Authentication;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using ProductHub.Contracts.Common.Enums;
using ProductHub.Contracts.Common;

namespace ProductHub.UnitTests.Authentication
{
    public sealed class RegisterEndpointTests
    {
        private readonly Mock<ISender> _sender;

        public RegisterEndpointTests()
        {
            _sender = new Mock<ISender>();
        }

        [Fact]
        public async Task Register_WithValidRequest_ReturnsCreatedJson()
        {
            // Arrange
            var command = new RegisterCommand("John","Doe","john@producthub.com","jdoe","Password123!","Password123!");

            var handlerResult = ProductHub.Contracts.Common.Result<string>.Success("Account created successfully.");

            _sender
                .Setup(s => s.Send(It.Is<RegisterCommand>(c => c.Email == "john@producthub.com"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(handlerResult);

            // Act
            var result = await AuthenticationEndpoints.Register(command, _sender.Object, CancellationToken.None);

            // Assert
            result.Should().BeOfType<JsonHttpResult<ApiResponse<string>>>();

            var json = (JsonHttpResult<ApiResponse<string>>)result;
            json.StatusCode.Should().Be(StatusCodes.Status201Created);
            json.Value.Should().NotBeNull();
            json.Value!.Code.Should().Be(ResponseCodes.Success);
            json.Value.Data.Should().Be("Account created successfully.");
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_ReturnsConflictJson()
        {
            // Arrange
            var command = new RegisterCommand("John","Doe","dup@producthub.com","jdoe","Password123!","Password123!");

            var handlerResult = ProductHub.Contracts.Common.Result<string>.Failure(new ApiError(ResponseCodes.Conflict, "User exists"));

            _sender
                .Setup(s => s.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(handlerResult);

            // Act
            var result = await AuthenticationEndpoints.Register(command, _sender.Object, CancellationToken.None);

            // Assert
            result.Should().BeOfType<JsonHttpResult<ApiResponse<string>>>();
            var json = (JsonHttpResult<ApiResponse<string>>)result;
            json.StatusCode.Should().Be(StatusCodes.Status409Conflict);
            json.Value!.Code.Should().Be(ResponseCodes.Conflict);
        }

        [Fact]
        public async Task Register_WithValidationError_ReturnsBadRequestJson()
        {
            // Arrange
            var command = new RegisterCommand("John","Doe","bad@producthub.com","jdoe","pass","pass");

            var handlerResult = ProductHub.Contracts.Common.Result<string>.Failure(new ApiError(ResponseCodes.ValidationError, "Invalid"));

            _sender
                .Setup(s => s.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(handlerResult);

            // Act
            var result = await AuthenticationEndpoints.Register(command, _sender.Object, CancellationToken.None);

            // Assert
            result.Should().BeOfType<JsonHttpResult<ApiResponse<string>>>();
            var json = (JsonHttpResult<ApiResponse<string>>)result;
            json.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            json.Value!.Code.Should().Be(ResponseCodes.ValidationError);
        }
    }
}
