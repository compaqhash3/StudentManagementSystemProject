using Microsoft.AspNetCore.Http;
using NLog;
using System.Threading.Tasks;

namespace StudentManagementSystem.API.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly NLog.ILogger _logger = LogManager.GetCurrentClassLogger();

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.Info($"Handling request: {context.Request.Method} {context.Request.Path}");
            await _next(context);
            _logger.Info($"Finished handling request.");
        }
    }
}
