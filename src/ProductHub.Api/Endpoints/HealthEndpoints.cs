using ProductHub.Contracts.Common;
using ProductHub.Contracts.Health;

namespace ProductHub.Api.Endpoints
{
    public static class HealthEndpoints
    {
        public static IEndpointRouteBuilder MapHealthEndpoints(
       this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet(
                    "/api/health",
                    GetHealth)
                .AllowAnonymous()
                .WithTags("Health")
                .WithName("HealthCheck")
                .Produces<ApiResponse<HealthResponse>>(
                    StatusCodes.Status200OK);

            return endpoints;
        }

        private static IResult GetHealth()
        {
            var health = new HealthResponse(
                "OK",
                DateTime.UtcNow);

            return Results.Ok(
                ApiResponse<HealthResponse>.Success(
                    health,
                    "Service is healthy"));
        }
    }
}
