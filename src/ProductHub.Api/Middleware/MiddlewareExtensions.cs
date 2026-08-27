namespace ProductHub.Api.Middleware
{
    public static class MiddlewareExtensions
    {
        public static WebApplication UseProductHubMiddleware(
       this WebApplication app)
        {
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseMiddleware<CorrelationIdMiddleware>();

            app.UseMiddleware<RequestLoggingMiddleware>();

            return app;
        }
    }
}
