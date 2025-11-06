using AutoMapper;
using StudentManagementSystem.Application.DTOs;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Domain.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;

        public AdminService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IJwtService jwtService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _mapper = mapper;
        }

        public async Task<ServiceResponse> RegisterAsync(AdminRegisterDto dto)
        {
            // Check if username exists
            var existing = (await _unitOfWork.Admins.GetAllAsync())
                .FirstOrDefault(a => a.UserName == dto.UserName);

            if (existing != null)
            {
                return new ServiceResponse
                {
                    Success = false,
                    Message = "Username already exists."
                };
            }

            // Map DTO to entity
            var admin = _mapper.Map<Admin>(dto);
            admin.PasswordHash = _passwordHasher.HashPassword(dto.Password);

            await _unitOfWork.Admins.AddAsync(admin);
            await _unitOfWork.SaveChangesAsync();

            return new ServiceResponse
            {
                Success = true,
                Message = "Admin registered successfully."
            };
        }

        public async Task<string?> LoginAsync(AdminLoginDto dto)
        {
            var admin = (await _unitOfWork.Admins.GetAllAsync())
                .FirstOrDefault(a => a.UserName == dto.UserName);

            if (admin == null)
                return null;

            // Verify password
            if (!_passwordHasher.VerifyPassword(dto.Password, admin.PasswordHash))
                return null;

            // Generate JWT
            var token = _jwtService.GenerateToken(admin.UserName, "Admin");
            return token;
        }
    }
}
