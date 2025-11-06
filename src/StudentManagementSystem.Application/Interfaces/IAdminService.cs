using StudentManagementSystem.Application.DTOs;


namespace StudentManagementSystem.Application.Interfaces;


public interface IAdminService
{
    Task<ServiceResponse> RegisterAsync(AdminRegisterDto dto);
    Task<string?> LoginAsync(AdminLoginDto dto);
}