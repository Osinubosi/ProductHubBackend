using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Authentication
{
    public sealed record CurrentUserResponse(
    Guid UserId,
    string Email);
}
