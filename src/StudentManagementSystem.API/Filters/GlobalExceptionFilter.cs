using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NLog;

namespace StudentManagementSystem.API.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        // Fully qualify NLog.ILogger to avoid ambiguity
        private static readonly NLog.ILogger _logger = LogManager.GetCurrentClassLogger();

        public void OnException(ExceptionContext context)
        {
            _logger.Error(context.Exception, "Unhandled exception occurred.");

            context.Result = new ObjectResult(new
            {
                Message = "An unexpected error occurred.",
                Details = context.Exception.Message
            })
            {
                StatusCode = 500
            };
        }
    }
}
