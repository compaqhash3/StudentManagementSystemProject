using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace StudentManagementSystem.Infrastructure.Logging;

public static class NLogExtensions
{
    public static ILoggingBuilder AddNLogDefaults(this ILoggingBuilder builder)
    {
        builder.ClearProviders();
        builder.AddNLog();
        return builder;
    }
}
