using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Application.Abstractions.Messages;
using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Features.Authentication.Command.Login
{
    public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, AuthResponse>
    {
        private readonly IAuthenticationService _authenticationService;

        public LoginCommandHandler(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var loginRequest = new LoginRequest(request.Email, request.Password);
            var authResponseApi = await _authenticationService.SignInAsync(loginRequest, cancellationToken);

            if (authResponseApi is null)
            {
                var error = new ApiError(ResponseCodes.Unauthorized, "Invalid credentials");
                return Result<AuthResponse>.Failure(error);
            }

            if (authResponseApi.Code == ResponseCodes.Unauthorized)
            {
                var error = new ApiError(ResponseCodes.Unauthorized, authResponseApi.Message ?? "Invalid credentials");
                return Result<AuthResponse>.Failure(error);
            }

            return Result<AuthResponse>.Success(authResponseApi.Data!);

        }
    }
}
