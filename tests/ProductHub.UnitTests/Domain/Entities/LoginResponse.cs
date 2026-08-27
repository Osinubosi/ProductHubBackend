using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.UnitTests.Domain.Entities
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
        public string Token { get; set; } = string.Empty;
    }
}
