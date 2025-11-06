using Microsoft.Extensions.DependencyInjection;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Application.Services;
using System.Reflection;

namespace StudentManagementSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register AutoMapper
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Register application services
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IStudentService, StudentService>();

            return services;
        }
    }
}
