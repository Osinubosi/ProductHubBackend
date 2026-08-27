using System;
using System.Collections.Generic;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Options;
using ProductHub.Infrastructure.Authentication;
using Xunit;

namespace ProductHub.UnitTests.Application.Authentication
{
    public class JwtTokenServiceTests
    {
        [Fact]
        public void GenerateToken_Should_Return_Jwt_Token()
        {
            // Arrange
            var userId = Guid.NewGuid();

            var service = CreateService();

            // Act
            var token = service.GenerateToken(
                userId,
                "admin@producthub.com",
                new[] { "Admin" },
                DateTime.UtcNow.AddHours(1));

            // Assert
            token.Should().NotBeNullOrWhiteSpace();
        }
        private JwtTokenService CreateService()
        {
            var options = Options.Create(new JwtOptions
            {
                Issuer = "test-issuer",
                Audience = "test-audience",
                SecretKey = "test-secret-key-which-is-long-enough"
            });

            return new JwtTokenService(options);
        }
    }
}
