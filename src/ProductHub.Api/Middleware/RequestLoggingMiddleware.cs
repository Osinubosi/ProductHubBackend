using System.Diagnostics;

namespace ProductHub.Api.Middleware
{
    public sealed class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var correlationId =
                context.Items[CorrelationIdMiddleware.HeaderName]
                    ?.ToString()
                ?? "N/A";

            var traceId = Activity.Current?.TraceId.ToString()
                          ?? context.TraceIdentifier;

            var request = context.Request;

            _logger.LogInformation(
                "HTTP Request Started | " +
                "Method: {Method} | " +
                "Path: {Path} | " +
                "TraceId: {TraceId} | " +
                "CorrelationId: {CorrelationId}",
                request.Method,
                request.Path,
                traceId,
                correlationId);

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                _logger.LogInformation(
                    "HTTP Request Completed | " +
                    "Method: {Method} | " +
                    "Path: {Path} | " +
                    "StatusCode: {StatusCode} | " +
                    "DurationMs: {DurationMs} | " +
                    "TraceId: {TraceId} | " +
                    "CorrelationId: {CorrelationId}",
                    request.Method,
                    request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    traceId,
                    correlationId);
            }
        }
    }
}
