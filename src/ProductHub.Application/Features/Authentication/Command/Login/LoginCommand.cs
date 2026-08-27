using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Authentication;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Authentication.Command.Login
{
    public sealed record LoginCommand
     (string Email,
       string Password
     ) : ICommand<AuthResponse>;
}
