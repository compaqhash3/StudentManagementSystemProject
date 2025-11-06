namespace StudentManagementSystem.Application.Interfaces;


public interface IJwtService
{
    string GenerateToken(string userName, string role);
}