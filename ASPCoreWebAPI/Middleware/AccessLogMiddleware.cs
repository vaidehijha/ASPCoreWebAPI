using System.Diagnostics;
using Microsoft.Extensions.Logging;


namespace ASPCoreWebAPI.Middleware
{
    public class AccessLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        public AccessLogMiddleware(RequestDelegate next, ILogger<AccessLogMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log Request
            var userId = context.User?.Identity?.Name ?? "Anonymous";
            var userRoles = context.User?.FindAll("role")?.Select(r => r.Value) ?? Array.Empty<string>();

            _logger.LogInformation("REQUEST: {Method} {Path} UserId={UserId} Roles=[{Roles}] IP={ClientIP}",
                context.Request.Method,
                context.Request.Path,
                userId,
                string.Join(",", userRoles),
                context.Connection.RemoteIpAddress);

            var stopwatch = Stopwatch.StartNew();

            // Call next middleware
            await _next(context);

            stopwatch.Stop();

            // Log Response
            _logger.LogInformation("RESPONSE: {Method} {Path} Status={StatusCode} took={ElapsedMs}ms UserId={UserId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                userId);
        }
    }
}
