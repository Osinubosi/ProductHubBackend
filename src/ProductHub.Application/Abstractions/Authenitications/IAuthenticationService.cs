using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Authenitications
{
    public interface IAuthenticationService
    {
        Task<ApiResponse<string>> RegisterAsync(
       RegisterRequest request,
       CancellationToken cancellationToken);

        Task<ApiResponse<AuthResponse>?> SignInAsync(
            LoginRequest request,
            CancellationToken cancellationToken);
    }
}
