using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Authentication.Command.Signup
{
    public sealed class RegisterCommandHandler : ICommandHandler<RegisterCommand, string>
    {
        private readonly IAuthenticationService _authenticationService;

        public RegisterCommandHandler(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<Result<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var registerRequest = new RegisterRequest(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Username,
                request.Password
            );
            var response = await _authenticationService.RegisterAsync(registerRequest, cancellationToken);

            if (response is null)
            {
                var error = new ApiError(ResponseCodes.BadRequest, "Registration failed");
                return Result<string>.Failure(error);
            }

            if (response.Code == ResponseCodes.Conflict)
            {
                var error = new ApiError(ResponseCodes.Conflict, response.Message ?? "User with this email already exists");
                return Result<string>.Failure(error);
            }

            if (response.Code == ResponseCodes.InternalServerError)
            {
                var error = new ApiError(ResponseCodes.InternalServerError, response.Message ?? "Internal server error");
                return Result<string>.Failure(error);
            }

            return Result<string>.Success(response.Data ?? string.Empty);
        }
    }
}
