using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Authentication.Command.Login
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
