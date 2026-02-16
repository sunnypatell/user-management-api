using System.Diagnostics;

namespace UserManagementApi.Middleware
{
    /// <summary>
    /// Logs every incoming HTTP request with method, path, status code,
    /// and elapsed time. Demonstrates custom middleware pipeline usage.
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var method = context.Request.Method;
            var path = context.Request.Path;
            var queryString = context.Request.QueryString;

            _logger.LogInformation("[REQUEST] {Method} {Path}{Query} - Started at {Time}",
                method, path, queryString, DateTime.UtcNow.ToString("HH:mm:ss.fff"));

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                var statusCode = context.Response.StatusCode;
                var elapsed = stopwatch.ElapsedMilliseconds;

                if (statusCode >= 400)
                {
                    _logger.LogWarning("[RESPONSE] {Method} {Path} - {StatusCode} ({Elapsed}ms)",
                        method, path, statusCode, elapsed);
                }
                else
                {
                    _logger.LogInformation("[RESPONSE] {Method} {Path} - {StatusCode} ({Elapsed}ms)",
                        method, path, statusCode, elapsed);
                }
            }
        }
    }
}
