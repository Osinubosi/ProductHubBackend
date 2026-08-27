using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.IntegrationTests.Domain.Entities
{
    public sealed class LoginResponse
    {
        public string? Code { get; set; }

        public string? Message { get; set; }

        public LoginData? Data { get; set; }

        public object? Error { get; set; }
    }

    public sealed class LoginData
    {
        // API returns AccessToken property name; expose Token for test compatibility
        public string AccessToken { get; set; } = string.Empty;

        public string Token => AccessToken;
    }
}
