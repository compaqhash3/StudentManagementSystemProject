using StudentManagementSystem.Application.DTOs;


namespace StudentManagementSystem.Application.Interfaces;


public interface IStudentService
{
    Task<StudentReadDto> CreateAsync(StudentCreateDto dto);
    Task<IEnumerable<StudentReadDto>> GetAllAsync();
    Task<StudentReadDto?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(int id, StudentUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}