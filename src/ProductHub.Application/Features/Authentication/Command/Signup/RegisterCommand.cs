using ProductHub.Application.Abstractions.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Authentication.Command.Signup
{
    public sealed record RegisterCommand
    (string FirstName,
        string LastName,
        string Email,
        string Username,
        string Password,
        string ConfirmPassword
    ) : ICommand<string>;
}
