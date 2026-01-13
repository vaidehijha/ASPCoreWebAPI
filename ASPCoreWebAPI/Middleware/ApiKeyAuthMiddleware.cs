using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ASPCoreWebAPI.Middleware
{
    public class ApiKeyAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ApiKeyOptions _options;
        private readonly ILogger<ApiKeyAuthMiddleware> _logger;

        public ApiKeyAuthMiddleware(RequestDelegate next, ILogger<ApiKeyAuthMiddleware> logger, IOptions<ApiKeyOptions> options)
        {
            _next = next;
            _logger = logger;
            _options = options.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip API Key check for Swagger endpoints
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/api/swagger") ||
                context.Request.Path.StartsWithSegments("/api-docs"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(_options.HeaderName, out var extractedApiKey))
            {
                _logger.LogWarning("🚫 Missing API Key: {HeaderName}", _options.HeaderName);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key missing!");
                return;
            }

            if (!string.Equals(extractedApiKey, _options.Key, StringComparison.Ordinal))
            {
                _logger.LogWarning("🚫 Invalid API Key");
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key!");
                return;
            }

            _logger.LogInformation("🔑 API Key validated");
            await _next(context);
        }
    }

    public class ApiKeyOptions
    {
        public string Key { get; set; } = string.Empty;
        public string HeaderName { get; set; } = "X-API-Key";
    }
}
