using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentManagementSystem.Infrastructure.RabbitMq.Consumers;

namespace StudentManagementSystem.Infrastructure.RabbitMq;

public static class RabbitMqExtensions
{
    public static IServiceCollection AddRabbitMq(this IServiceCollection services, IConfiguration config)
    {
        var host = config["RabbitMQ:Host"] ?? "localhost";
        var user = config["RabbitMQ:Username"] ?? "guest";
        var pass = config["RabbitMQ:Password"] ?? "guest";

        services.AddMassTransit(x =>
        {
            x.AddConsumer<StudentCreatedConsumer>();

            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(host, h =>
                {
                    h.Username(user);
                    h.Password(pass);
                });

                cfg.ReceiveEndpoint("student-created-queue", e =>
                {
                    e.ConfigureConsumer<StudentCreatedConsumer>(ctx);
                });
            });
        });

        return services;
    }
}
