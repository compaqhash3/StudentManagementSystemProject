using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Admin>(b =>
        {
            b.HasKey(a => a.Id);
            b.Property(a => a.UserName).IsRequired().HasMaxLength(100);
            b.Property(a => a.PasswordHash).IsRequired();
            b.Property(a => a.Role).IsRequired();
            b.Property(a => a.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<Student>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.Name).IsRequired().HasMaxLength(200);
            b.Property(s => s.Email).IsRequired().HasMaxLength(200);
            b.Property(s => s.Course).IsRequired().HasMaxLength(100);
            b.Property(s => s.DateOfBirth).IsRequired();
            b.Property(s => s.CreatedAt).IsRequired();
        });
    }
}
