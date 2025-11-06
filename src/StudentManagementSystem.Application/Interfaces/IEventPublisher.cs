using System.Threading.Tasks;

namespace StudentManagementSystem.Application.Interfaces
{
    public interface IEventPublisher
    {
        Task PublishStudentCreatedAsync(int id, string fullName, string email, DateTime createdAt);
    }
}
