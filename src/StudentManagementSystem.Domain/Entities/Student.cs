using StudentManagementSystem.Domain.Common;


namespace StudentManagementSystem.Domain.Entities;


public class Student : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Course { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}