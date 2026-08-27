using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using ProductHub.Api.Endpoints;
using MediatR;
using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;
using System.Runtime.CompilerServices;
using ProductHub.Application.Features.Authentication.Command.Login;

[assembly: InternalsVisibleTo("ProductHub.UnitTests")]
namespace ProductHub.UnitTests.Authentication
{
    public sealed class LoginEndpointTests
    {
        private readonly Mock<ISender>
            _sender;

        public LoginEndpointTests()
        {
            _sender = new Mock<ISender>();
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnOk()
        {
            // Arrange
            var request = new LoginRequest
            (
                Email :"admin@producthub.com",
                Password : "Password123!"
            );

            var authResponse = new AuthResponse(UserId:Guid.NewGuid(), 
                Email: "admin@producthub.com", 
                AccessToken: "eyJ.test", 
                ExpiresAt: DateTime.UtcNow.AddHours(1));



            var command = new ProductHub.Application.Features.Authentication.Command.Login.LoginCommand(request.Email, request.Password);

            var handlerResult = ProductHub.Contracts.Common.Result<AuthResponse>.Success(authResponse);

            _sender
                .Setup(s => s.Send(
                    It.Is<LoginCommand>(c => c.Email == request.Email),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(handlerResult);

            // Act
            var result = await AuthenticationEndpoints.LoginAsync(command, _sender.Object, CancellationToken.None);

            // Assert
            result.Should()
                .BeOfType<Ok<ApiResponse<AuthResponse>>>();

            var okResult =
                (Ok<ApiResponse<AuthResponse>>)result;

            okResult.Value.Should().NotBeNull();

            okResult.Value!.Data.Should().NotBeNull();

            okResult.Value.Data!.AccessToken
                .Should()
                .NotBeNullOrWhiteSpace();

            okResult.Value.Data.AccessToken
                .Should()
                .StartWith("eyJ");

            _sender.Verify(s => s.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }


        [Fact]
        public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
        {
            // Arrange
            var request = new LoginRequest
            (
                Email :"admin@producthub.com",
                Password: "WrongPassword123!"
            );

            var command = new ProductHub.Application.Features.Authentication.Command.Login.LoginCommand(request.Email, request.Password);

            var handlerResult = ProductHub.Contracts.Common.Result<AuthResponse>.Failure(new ApiError(ResponseCodes.Unauthorized, "Invalid email or password."));

            _sender
                .Setup(s => s.Send(
                    It.Is<LoginCommand>(c => c.Email == request.Email),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(handlerResult);

            // Act
            var result = await AuthenticationEndpoints.LoginAsync(command, _sender.Object, CancellationToken.None);

            // Assert
            result.Should()
                .BeOfType<UnauthorizedHttpResult>();

            var unauthorizedResult =
                (UnauthorizedHttpResult)result;

            unauthorizedResult.StatusCode
                .Should()
                .Be(StatusCodes.Status401Unauthorized);

            _sender.Verify(
                x => x.Send(
                    It.Is<LoginCommand>(c => c.Email == request.Email),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }


        [Fact]
        public async Task Login_WhenAuthenticationReturnsNull_ShouldReturnNotFound()
        {
            // Arrange
            var request = new LoginRequest
            (
                Email :"admin@producthub.com",
                Password: "Password123!"
            );

            var command = new LoginCommand(request.Email, request.Password);

            _sender
                .Setup(s => s.Send(
                    It.Is<LoginCommand>(c => c.Email == request.Email),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Result<AuthResponse>?)null);

            // Act
            var result = await AuthenticationEndpoints.LoginAsync(command, _sender.Object, CancellationToken.None);

            // Assert
            result.Should()
                .BeOfType<JsonHttpResult<ApiResponse<AuthResponse>>>();

            var jsonResult =
                (JsonHttpResult<ApiResponse<AuthResponse>>)result;

            jsonResult.StatusCode
                .Should()
                .Be(StatusCodes.Status401Unauthorized);

            jsonResult.Value.Should().NotBeNull();

            jsonResult.Value!.Code
                .Should()
                .Be(ResponseCodes.Unauthorized);

            jsonResult.Value.Message
                .Should()
                .Be("Invalid email or password.");

            jsonResult.Value.Errors
                .Should()
                .NotBeNull();

            _sender.Verify(
                x => x.Send(
                    It.Is<LoginCommand>(c => c.Email == request.Email),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }


        [Fact]
        public async Task Login_ShouldPassCancellationToken()
        {
            // Arrange
            var request = new LoginRequest
            (
                Email :"admin@producthub.com",
                Password: "Password123!"
            );

            using var cts =
                new CancellationTokenSource();

            var authResponse = new AuthResponse(UserId: Guid.NewGuid(),
                Email: "admin@producthub.com",
                AccessToken: "eyJ.test",
                ExpiresAt: DateTime.UtcNow.AddHours(1));

            var serviceResponse =
                ApiResponse<AuthResponse>.Success(
                    authResponse,
                    "Login successful.");

            var command = new ProductHub.Application.Features.Authentication.Command.Login.LoginCommand(request.Email, request.Password);

            var handlerResult = ProductHub.Contracts.Common.Result<AuthResponse>.Success(authResponse);

            _sender
                .Setup(s => s.Send(
                    It.Is<LoginCommand>(c => c.Email == request.Email),
                    cts.Token))
                .ReturnsAsync(handlerResult);

            // Act
            await AuthenticationEndpoints.LoginAsync(command, _sender.Object, cts.Token);

            // Assert
            _sender.Verify(s => s.Send(It.IsAny<LoginCommand>(), cts.Token), Times.Once);
        }
    }
}
