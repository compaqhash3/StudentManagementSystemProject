using StudentManagementSystem.Domain.Common;
using StudentManagementSystem.Domain.Enums;


namespace StudentManagementSystem.Domain.Entities;


public class Admin : BaseEntity
{
    public string UserName { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public Role Role { get; set; } = Role.Admin;
}