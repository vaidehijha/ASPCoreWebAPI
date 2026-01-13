using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ASPCoreWebAPI.Filters
{
    public class ApiLogActionFilter : IActionFilter
    {
        private readonly ILogger<ApiLogActionFilter> _logger;
        private readonly Stopwatch _stopwatch = new Stopwatch();

        public ApiLogActionFilter(ILogger<ApiLogActionFilter> logger)
        {
            _logger = logger;
        }

        // Action se PEHLE chalega
        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch.Restart();

            var controller = context.Controller.GetType().Name;
            var action = context.ActionDescriptor.DisplayName;
            var user = context.HttpContext.User?.Identity?.Name ?? "Anonymous";

            _logger.LogInformation("🎯 ACTION START: {Controller}.{Action} User={User}",
                controller, action, user);
        }

        // Action ke BAAD chalega
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();

            var controller = context.Controller.GetType().Name;
            var action = context.ActionDescriptor.DisplayName;
            var user = context.HttpContext.User?.Identity?.Name ?? "Anonymous";
            var statusCode = context.HttpContext.Response.StatusCode;

            _logger.LogInformation("✅ ACTION END: {Controller}.{Action} User={User} Status={Status} Took={Elapsed}ms",
                controller, action, user, statusCode, _stopwatch.ElapsedMilliseconds);
        }
    }
}
