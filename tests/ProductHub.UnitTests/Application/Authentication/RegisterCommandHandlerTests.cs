using FluentAssertions;
using Moq;
using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Application.Features.Authentication.Command.Signup;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Authentication;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ProductHub.UnitTests.Application.Authentication
{
    public sealed class RegisterCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WithSuccessfulRegistration_ReturnsSuccess()
        {
            // Arrange
            var authService = new Mock<IAuthenticationService>();

            var apiResponse = ApiResponse<string>.Success(
                "Account created successfully.",
                "Account created successfully.",
                ResponseCodes.Success);

            authService
                .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(apiResponse);

            var handler = new RegisterCommandHandler(authService.Object);

            var command = new RegisterCommand(
                "John",
                "Doe",
                "john.doe@producthub.com",
                "johndoe",
                "Password123!",
                "Password123!");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be("Account created successfully.");
        }

        [Fact]
        public async Task Handle_WithDuplicateEmail_ReturnsConflictFailure()
        {
            // Arrange
            var authService = new Mock<IAuthenticationService>();

            var apiResponse = ApiResponse<string>.Failure(
                ResponseCodes.Conflict,
                "User with this email already exists.");

            authService
                .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(apiResponse);

            var handler = new RegisterCommandHandler(authService.Object);

            var command = new RegisterCommand(
                "John",
                "Doe",
                "duplicate@producthub.com",
                "jdoe",
                "Password123!",
                "Password123!");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsFailure.Should().BeTrue();
            result.Error.Should().NotBeNull();
            result.Error.Code.Should().Be(ResponseCodes.Conflict);
        }

        [Fact]
        public async Task Handle_WhenServiceReturnsNull_ReturnsBadRequestFailure()
        {
            // Arrange
            var authService = new Mock<IAuthenticationService>();

            authService
                .Setup(s => s.RegisterAsync(It.IsAny<RegisterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ApiResponse<string>?)null);

            var handler = new RegisterCommandHandler(authService.Object);

            var command = new RegisterCommand(
                "John",
                "Doe",
                "john.null@producthub.com",
                "jnull",
                "Password123!",
                "Password123!");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.IsFailure.Should().BeTrue();
            result.Error.Should().NotBeNull();
            result.Error.Code.Should().Be(ResponseCodes.BadRequest);
        }
    }
}
