using MassTransit;
using StudentManagementSystem.Application.Messages;

namespace StudentManagementSystem.Infrastructure.RabbitMq.Consumers
{
    public class StudentCreatedConsumer : IConsumer<StudentCreatedEvent>
    {
        public Task Consume(ConsumeContext<StudentCreatedEvent> context)
        {
            var message = context.Message;
            Console.WriteLine($"[StudentCreatedConsumer] Received StudentCreatedEvent: " +
                              $"Id={message.Id}, Name={message.FullName}, Email={message.Email}, CreatedAt={message.CreatedAt}");
            return Task.CompletedTask;
        }
    }
}
