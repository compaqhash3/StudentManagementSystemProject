namespace StudentManagementSystem.Application.DTOs;

public class AdminRegisterDto
{
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Role { get; set; } = "Admin";
}