using ProductHub.Contracts.Common;
using System.Net;
using System.Text.Json;

namespace ProductHub.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(
                    context,
                    exception);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                context.TraceIdentifier);

            var (statusCode, responseCode, message) =
                exception switch
                {
                    ArgumentException =>
                        (
                            HttpStatusCode.BadRequest,
                            ResponseCodes.ValidationError,
                            exception.Message
                        ),

                    InvalidOperationException =>
                        (
                            HttpStatusCode.Conflict,
                            ResponseCodes.Conflict,
                            exception.Message
                        ),

                    KeyNotFoundException =>
                        (
                            HttpStatusCode.NotFound,
                            ResponseCodes.NotFound,
                            exception.Message
                        ),

                    _ =>
                        (
                            HttpStatusCode.InternalServerError,
                            ResponseCodes.InternalServerError,
                            "An unexpected error occurred."
                        )
                };

            var response =
                ApiResponse<object>.Failure(
                    responseCode,
                    message,
                    new[]
                    {
                    new ApiError(
                        responseCode,
                        message)
                    });

            context.Response.StatusCode =
                (int)statusCode;

            context.Response.ContentType =
                "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
