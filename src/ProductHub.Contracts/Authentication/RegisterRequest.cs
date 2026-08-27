using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Authentication
{
    public sealed record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string UserName = "",
    string Password = "");
}
