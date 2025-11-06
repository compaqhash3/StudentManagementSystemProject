using StudentManagementSystem.Domain.Entities;


namespace StudentManagementSystem.Application.Interfaces;


public interface IUnitOfWork : IDisposable
{
    IRepository<Student> Students { get; }
    IRepository<Admin> Admins { get; }
    Task<int> SaveChangesAsync();
}