using AutoMapper;
using StudentManagementSystem.Application.DTOs;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Application.Messages;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IEventPublisher _eventPublisher;

        public StudentService(IUnitOfWork unitOfWork, IMapper mapper, IEventPublisher eventPublisher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _eventPublisher = eventPublisher;
        }

        public async Task<IEnumerable<StudentReadDto>> GetAllAsync()
        {
            var students = await _unitOfWork.Students.GetAllAsync();
            return _mapper.Map<IEnumerable<StudentReadDto>>(students);
        }

        public async Task<StudentReadDto?> GetByIdAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
                return null;

            return _mapper.Map<StudentReadDto>(student);
        }

        public async Task<StudentReadDto> CreateAsync(StudentCreateDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            await _unitOfWork.Students.AddAsync(student);
            await _unitOfWork.SaveChangesAsync();

            // Publish event using interface
            await _eventPublisher.PublishStudentCreatedAsync(
                student.Id,
                student.Name,
                student.Email,
                DateTime.UtcNow
            );

            return _mapper.Map<StudentReadDto>(student);
        }

        public async Task<bool> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
                return false;

            _mapper.Map(dto, student);
            _unitOfWork.Students.Update(student);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
                return false;

            _unitOfWork.Students.Remove(student);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
