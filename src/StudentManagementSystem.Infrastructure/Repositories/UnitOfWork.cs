using StudentManagementSystem.Domain.Entities;
using StudentManagementSystem.Infrastructure.Data;
using StudentManagementSystem.Application.Interfaces;

namespace StudentManagementSystem.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private Repository<Student>? _students;
    private Repository<Admin>? _admins;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    // Expose repositories via the Infrastructure IRepository<T>
    // Note: IUnitOfWork is defined in Application layer; it expects IRepository<Student> etc.
    // The concrete types here are Repository<T> which implement IRepository<T>.
    public IRepository<Student> Students => _students ??= new Repository<Student>(_context);
    public IRepository<Admin> Admins => _admins ??= new Repository<Admin>(_context);

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
