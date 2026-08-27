using Microsoft.AspNetCore.Identity;
using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Common.Enums;
using ProductHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Infrastructure.Authentication
{
    public sealed class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        public AuthenticationService(
            UserManager<ApplicationUser> userManager,
            IJwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<ApiResponse<AuthResponse>?> SignInAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var normalizedEmail = request.Email.Trim();

                var user = await _userManager.FindByEmailAsync(
                    normalizedEmail);
                if(user is null)
                    return null;
                
                if(!await _userManager.CheckPasswordAsync(user, request.Password))
                    return ApiResponse<AuthResponse>.Failure(ResponseCodes.Unauthorized, "Invalid credentials.");

                       

                var expiresAt = DateTime.UtcNow.AddHours(1);
                var assessToken = _jwtTokenService.GenerateToken(
                    user.Id,
                    user.Email!,
                    await _userManager.GetRolesAsync(user),
                    expiresAt);

                var data = new AuthResponse(user.Id, request.Email.Trim(), assessToken, expiresAt);

                return ApiResponse<AuthResponse>.Success(data, "Login successful.");

            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<ApiResponse<string>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var normalizedEmail = request.Email.Trim();

                var existingUser =
                     await _userManager.FindByEmailAsync(normalizedEmail);

                if (existingUser is not null)
                    return ApiResponse<string>.Failure(ResponseCodes.Conflict, "User with this email already exists.");

                var user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    UserName = normalizedEmail,
                    Email = normalizedEmail,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(
                                       user,
                                       request.Password);

                if(!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => new ApiError(e.Code, e.Description)).ToList();
                    return ApiResponse<string>.Failure(ResponseCodes.ValidationError, "User registration failed.", errors);
                }

                var roles = await _userManager.GetRolesAsync(user);

                //return ResponseCodes;


                return ApiResponse<string>.Success("Account created successfully.", "Account created successfully.", ResponseCodes.Success);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
