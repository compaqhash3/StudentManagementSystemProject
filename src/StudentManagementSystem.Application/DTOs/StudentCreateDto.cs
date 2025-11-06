namespace StudentManagementSystem.Application.DTOs;

public class StudentCreateDto
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Course { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}