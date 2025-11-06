using AutoMapper;
using StudentManagementSystem.Application.DTOs;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AdminRegisterDto, Admin>();
            CreateMap<StudentCreateDto, Student>();          
            CreateMap<Student, StudentReadDto>();            
            CreateMap<StudentUpdateDto, Student>();          
        }
    }
}
