using MassTransit;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Application.Messages;

namespace StudentManagementSystem.Infrastructure.RabbitMq.Publishers
{
    public class StudentCreatedPublisher : IEventPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public StudentCreatedPublisher(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public async Task PublishStudentCreatedAsync(int id, string fullName, string email, DateTime createdAt)
        {
            var message = new StudentCreatedEvent
            {
                Id = id,
                FullName = fullName,
                Email = email,
                CreatedAt = createdAt
            };

            await _publishEndpoint.Publish(message);
        }
    }
}
