using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Infrastructure.Data;
using StudentManagementSystem.Infrastructure.Identity;
using StudentManagementSystem.Infrastructure.Logging;
using StudentManagementSystem.Infrastructure.RabbitMq;
using StudentManagementSystem.Infrastructure.RabbitMq.Publishers;
using StudentManagementSystem.Infrastructure.Repositories;

namespace StudentManagementSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // DbContext
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        // Unit of Work / Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Identity helpers
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();

        // RabbitMQ via MassTransit
        services.AddRabbitMq(config);

        // Logging
        services.AddLogging(builder => builder.AddNLogDefaults());

        // RabbitMQ Publisher — register interface only
        services.AddScoped<IEventPublisher, StudentCreatedPublisher>();

        return services;
    }
}
