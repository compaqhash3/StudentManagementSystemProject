namespace StudentManagementSystem.Application.DTOs;

public class StudentReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Course { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; }
}