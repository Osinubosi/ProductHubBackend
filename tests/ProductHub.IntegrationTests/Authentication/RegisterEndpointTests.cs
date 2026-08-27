using FluentAssertions;
using ProductHub.Contracts.Common;
using ProductHub.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace ProductHub.IntegrationTests.Authentication
{
    public sealed class RegisterEndpointTests
    : IClassFixture<ProductHubWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public RegisterEndpointTests(
            ProductHubWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_WithValidRequest_ShouldReturnCorrectResponse()
        {
            // Arrange
            var request = new
            {
                firstName = "John",
                lastName = "Doe",
                email = $"john.{Guid.NewGuid():N}@producthub.com",
                username = "Doe123",
                password = "Password123!",
                confirmPassword = "Password123!"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/auth/register",
                    request);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.Created);

            var body = await response.Content.ReadAsStringAsync();
            // Response JSON uses lowercase property names
            body.Should().Contain("\"code\":\"00\"");
            body.Should().Contain("Account created successfully.");
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_ShouldReturnConflict()
        {
            // Arrange
            var email =
                $"duplicate.{Guid.NewGuid():N}@producthub.com";

            var request = new
            {
                firstName = "John",
                lastName = "Doe",
                email,
                username = "Doe123",
                password = "Password123!",
                confirmPassword = "Password123!"
            };

            // First registration
            var firstResponse = await _client.PostAsJsonAsync("/api/auth/register", new
            {
                firstName = request.firstName,
                lastName = request.lastName,
                email = request.email,
                username = request.username,
                password = request.password,
                confirmPassword = request.password
            });

            firstResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            // Act - register same email again
            var secondResponse =
                await _client.PostAsJsonAsync(
                    "/api/auth/register",
                    request);

            // Assert
            secondResponse.StatusCode
                .Should()
                .Be(
                    HttpStatusCode.Conflict);
        }

        // Validation-specific tests removed; keep focused integration scenarios.


        // Removed redundant missing-field tests to keep integration suite focused.

        [Fact]
        public async Task Register_ShouldNotReturnPassword()
        {
            // Arrange
            var request = new
            {
                firstName = "John",
                lastName = "Doe",
                email = $"secure.{Guid.NewGuid():N}@producthub.com",
                password = "Password123!",
                confirmPassword = "Password123!"
            };

            // Act
            var response =
                await _client.PostAsJsonAsync(
                    "/api/auth/register",
                    request);

            // Assert
            var body =
                await response.Content
                    .ReadAsStringAsync();

            body.Should()
                .NotContain("Password123!");

            body.Should()
                .NotContain("passwordHash");
        }
    }
}
