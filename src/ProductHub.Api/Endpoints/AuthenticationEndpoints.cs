
using MediatR;
using ProductHub.Application.Abstractions.Authenitications;
using ProductHub.Application.Features.Authentication.Command.Login;
using ProductHub.Application.Features.Authentication.Command.Signup;
using ProductHub.Contracts.Authentication;
using ProductHub.Contracts.Common;

namespace ProductHub.Api.Endpoints
{
    public static class AuthenticationEndpoints
    {
        public static IEndpointRouteBuilder MapAuthenticationEndpoints(
        this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints
                .MapGroup("/api/auth")
                .WithTags("Authentication");

            group.MapPost(
                    "/register",
                    Register)
                .AllowAnonymous()
                .WithName("Register")
                .Produces<ApiResponse<AuthResponse>>(StatusCodes.Status201Created)
                .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
                .Produces<ApiResponse<object>>(StatusCodes.Status409Conflict);

            group.MapPost(
                    "/login",
                    LoginAsync)
                .AllowAnonymous()
                .WithName("Login")
                .Produces<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)
                .Produces<ApiResponse<object>>(StatusCodes.Status401Unauthorized);

            group.MapGet(
                    "/me",
                    GetCurrentUser)
                .RequireAuthorization()
                .WithName("GetCurrentUser")
                .Produces<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)
                .Produces<ApiResponse<object>>(StatusCodes.Status401Unauthorized);

            return endpoints;
        }

        public static async Task<IResult> Register(
       RegisterCommand request,
       ISender sender,
       CancellationToken cancellationToken)
        {
            var result = await sender.Send(request,cancellationToken);

            if (result.Code == ResponseCodes.Conflict)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.Conflict,
                    result.Error.Description ?? "User with this email already exists.",
                    new[]
                    {
                        new ApiError(
                            "EMAIL_ALREADY_EXISTS",
                            "A user with this email already exists.")
                    });
                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status409Conflict);
            }

            if(result.Code == ResponseCodes.ValidationError)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.ValidationError,
                    result.Error.Description ?? "Validation error occurred.",
                    new[]
                    {
                        new ApiError(
                            "VALIDATION_ERROR",
                            "Validation error occurred.")
                    });
                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status400BadRequest);
            }

            if(result.Code == ResponseCodes.InternalServerError)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.InternalServerError,
                    result.Error.Description ?? "An unexpected error occurred.",
                    new[]
                    {
                        new ApiError(
                            "INTERNAL_SERVER_ERROR",
                            "An unexpected error occurred.")
                    });
                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status500InternalServerError);
            }

           

            var successResponse = ApiResponse<string>.Success(result.Value);
            return Results.Json(successResponse, statusCode: StatusCodes.Status201Created);


        }

        public static async Task<IResult> LoginAsync(LoginCommand request, ISender seeder,
                    CancellationToken cancellationToken)
        {
            var result = await seeder.Send(request, cancellationToken);

            // If the handler returned null, surface a 401 JSON response (test expects this shape)
            if (result is null)
            {
                var response = ApiResponse<AuthResponse>.Failure(
                    ResponseCodes.Unauthorized,
                    "Invalid email or password.",
                    new[]
                    {
                        new ApiError(
                            ResponseCodes.Unauthorized,
                            "Invalid email or password.")
                    });

                return Results.Json(response, statusCode: StatusCodes.Status401Unauthorized);
            }

            // If authentication failed, return 401 Unauthorized (no body) to match unit tests
            if (!result.IsSuccess)
            {
                return Results.Unauthorized();
            }

            var successResponse = ApiResponse<AuthResponse>.Success(result.Value!, "Login successful", ResponseCodes.Success);
            return Results.Ok(successResponse);
        }
     
        

        public static IResult GetCurrentUser(
            HttpContext httpContext)
        {
            var userId =
                httpContext.User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var email =
                httpContext.User.FindFirst(
                    System.Security.Claims.ClaimTypes.Email)?.Value;

            if (!Guid.TryParse(userId, out var parsedUserId))
            {
                var response = ApiResponse<CurrentUserResponse>.Failure(
                    ResponseCodes.Unauthorized,
                    "Authentication is required.");

                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status401Unauthorized);
            }

            var result = new CurrentUserResponse(
                parsedUserId,
                email ?? string.Empty);

            return Results.Ok(
                ApiResponse<CurrentUserResponse>.Success(
                    result,
                    "User retrieved successfully"));
        }
    }
}
