using AutoMapper;
using FluentAssertions;
using Moq;
using StudentManagementSystem.Application.DTOs;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Application.Services;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Tests.ApplicationTests
{
    public class StudentServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly StudentService _service;

        public StudentServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _service = new StudentService(_unitOfWorkMock.Object, _mapperMock.Object, null!);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMappedStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Alice", Email = "alice@school.com" },
                new Student { Id = 2, Name = "Bob", Email = "bob@school.com" }
            };

            _unitOfWorkMock.Setup(u => u.Students.GetAllAsync()).ReturnsAsync(students);

            var dtoList = new List<StudentReadDto>
            {
                new StudentReadDto { Id = 1, Name = "Alice" },
                new StudentReadDto { Id = 2, Name = "Bob" }
            };

            _mapperMock.Setup(m => m.Map<IEnumerable<StudentReadDto>>(students))
                       .Returns(dtoList);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            result.First().Name.Should().Be("Alice");
            _unitOfWorkMock.Verify(u => u.Students.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_Should_Add_And_Return_Student()
        {
            // Arrange
            var dto = new StudentCreateDto { Name = "John", Email = "john@test.com" };
            var student = new Student { Id = 1, Name = "John", Email = "john@test.com" };

            _mapperMock.Setup(m => m.Map<Student>(dto)).Returns(student);
            _mapperMock.Setup(m => m.Map<StudentReadDto>(student)).Returns(new StudentReadDto { Id = 1, Name = "John" });

            _unitOfWorkMock.Setup(u => u.Students.AddAsync(It.IsAny<Student>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new StudentService(_unitOfWorkMock.Object, _mapperMock.Object, null!);

            // Act
            var result = await service.CreateAsync(dto);

            // Assert
            result.Id.Should().Be(1);
            result.Name.Should().Be("John");
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}
