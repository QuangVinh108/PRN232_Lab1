using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PRN232.Lab1.IdentityService.Middleware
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

            var requestPath = context.Request.Path;
            var requestMethod = context.Request.Method;

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                var statusCode = context.Response.StatusCode;
                var executionTimeMs = stopwatch.ElapsedMilliseconds;

                _logger.LogInformation(
                    "HTTP {Method} {Path} responded {StatusCode} in {Elapsed} ms",
                    requestMethod,
                    requestPath,
                    statusCode,
                    executionTimeMs
                );
            }
        }
    }
}
