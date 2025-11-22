using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Hospital.WebUI.Middlewares
{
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
            var user = context.User.Identity?.IsAuthenticated == true
                ? context.User.Identity.Name
                : "Anonymous";

            _logger.LogInformation("➡️ Request {Method} {Path} by {User}", context.Request.Method, context.Request.Path, user);

            await _next(context);

            stopwatch.Stop();
            _logger.LogInformation("⬅️ Response {StatusCode} for {Path} in {Elapsed}ms",
                context.Response.StatusCode, context.Request.Path, stopwatch.ElapsedMilliseconds);
        }
    }
}
