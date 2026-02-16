namespace UserManagementApi.Middleware
{
    /// <summary>
    /// Simple API key authentication middleware.
    /// Requires an "X-Api-Key" header matching the configured key.
    /// GET requests are allowed without authentication for read access.
    /// Mutating operations (POST, PUT, DELETE) require a valid API key.
    /// </summary>
    public class ApiKeyAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyAuthMiddleware> _logger;
        private readonly string _apiKey;

        public ApiKeyAuthMiddleware(RequestDelegate next, ILogger<ApiKeyAuthMiddleware> logger, IConfiguration config)
        {
            _next = next;
            _logger = logger;
            _apiKey = config["ApiSettings:ApiKey"] ?? "eventease-api-key-2026";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? "";
            var method = context.Request.Method;

            // Skip auth for non-API routes (e.g., Swagger)
            if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            // Allow GET requests without authentication (read-only access)
            if (method.Equals("GET", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            // Require API key for mutating operations
            if (!context.Request.Headers.TryGetValue("X-Api-Key", out var providedKey) ||
                !providedKey.Equals(_apiKey))
            {
                _logger.LogWarning("[AUTH] Unauthorized {Method} {Path} - missing or invalid API key",
                    method, path);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Unauthorized. Provide a valid API key in the 'X-Api-Key' header for write operations."
                });
                return;
            }

            _logger.LogInformation("[AUTH] Authorized {Method} {Path}", method, path);
            await _next(context);
        }
    }
}
