using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using StudentManagementSystem.API;
using StudentManagementSystem.Application.DTOs;
using FluentAssertions;

namespace StudentManagementSystem.Tests.ApiTests
{
    public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AuthControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_ShouldReturnOk_WhenValidData()
        {
            var dto = new AdminRegisterDto
            {
                UserName = "testuser",
                Password = "Password123!",
                Role = "Admin"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", dto);
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
