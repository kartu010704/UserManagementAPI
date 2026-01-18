
namespace UserManagementApi.Middleware;

public class ApiKeyAuthMiddleware
{
    private readonly RequestDelegate _next;
    private const string HeaderName = "x-api-key";

    public ApiKeyAuthMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ILogger<ApiKeyAuthMiddleware> logger, IConfiguration cfg)
    {
        var configuredKey = cfg["API_KEY"];

        // If not configured, skip enforcement (but expose a warning header for reviewers)
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            context.Response.Headers["x-auth-warning"] = "API key not configured; auth skipped in dev";
            await _next(context);
            return;
        }

        var clientKey = context.Request.Headers[HeaderName].FirstOrDefault();

        if (clientKey != configuredKey)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: invalid API key" });
            return;
        }

        await _next(context);
    }
}
