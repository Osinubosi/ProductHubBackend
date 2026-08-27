using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using ProductHub.Api.Endpoints;
using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace ProductHub.IntegrationTests.Authentication
{
    public sealed class LoginEndpointTests : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly ProductHubWebApplicationFactory _factory;
        public LoginEndpointTests(
        ProductHubWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnToken()
        {
            // Arrange
            await _factory.InitializeDatabaseAsync();

            var request = new
            {
                email = "admin@producthub.com",
                password = "Password123!"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/auth/login",
                    request);

            var body =
                await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode
                .Should()
                .Be(
                    HttpStatusCode.OK,
                    $"Login failed. Response: {body}");

            body.Should()
                .Contain("accessToken");
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
        {
            // Arrange
            await _factory.InitializeDatabaseAsync();

            var request = new
            {
                email = "admin@producthub.com",
                password = "WrongPassword123!"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/auth/login",
                    request);

            var body =
                await response.Content.ReadAsStringAsync();

            // Debug
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {body}");

            // Assert
            response.StatusCode
                .Should()
                .Be(
                    HttpStatusCode.Unauthorized,
                    $"Response was: {body}");
        }

        [Fact]
        public async Task Login_WithUnknownUser_ShouldReturnUnauthorized()
        {
            // Arrange
            var request = new
            {
                email = "unknown@producthub.com",
                password = "Password123!"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/auth/login",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.Unauthorized);
        }
    }
}
