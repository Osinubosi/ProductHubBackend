using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using ProductHub.Contracts.Authentication;
using ProductHub.IntegrationTests.Domain.Entities;

namespace ProductHub.IntegrationTests.Infrastructure
{
    public static class AuthenticationTestHelper
    {
        public static async Task AuthenticateAsAdminAsync(
            HttpClient client)
        {
            var request = new
            {
                email = "admin@producthub.com",
                password = "Password123!"
            };

            var response =
                await client.PostAsJsonAsync(
                    "/api/auth/login",
                    request);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            response.IsSuccessStatusCode
                .Should()
                .BeTrue(
                    $"Login failed. " +
                    $"StatusCode: {(int)response.StatusCode} " +
                    $"{response.StatusCode}. " +
                    $"Response: {responseBody}");

            var result =
                System.Text.Json.JsonSerializer
                    .Deserialize<LoginResponse>(
                        responseBody,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

            result.Should().NotBeNull();

            result!.Data.Should().NotBeNull();

            result.Data!.Token
                .Should()
                .NotBeNullOrWhiteSpace();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    result.Data.Token);
        }
    }
}
