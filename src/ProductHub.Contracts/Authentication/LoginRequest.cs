using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Authentication
{
    public sealed record LoginRequest(
    string Email,
    string Password);
}
