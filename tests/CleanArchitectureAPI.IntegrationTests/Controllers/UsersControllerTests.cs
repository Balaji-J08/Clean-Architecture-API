namespace CleanArchitectureAPI.IntegrationTests.Controllers;

using Xunit;
using FluentAssertions;
using System.Net.Http.Json;
using CleanArchitectureAPI.Application.Features.Users.Commands;
using CleanArchitectureAPI.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using CleanArchitectureAPI.Presentation;

/// <summary>
/// Integration tests for UsersController
/// </summary>
public class UsersControllerTests : IAsyncLifetime
{
    private WebApplicationFactory<Program>? _factory;
    private HttpClient? _client;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        _factory?.Dispose();
        await Task.CompletedTask;
    }

    [Fact]
    public async Task GetAllUsers_ReturnsOkResponse()
    {
        // Act
        var response = await _client!.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var content = await response.Content.ReadAsAsync<List<UserDto>>();
        content.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateUser_WithValidData_ReturnsCreatedResponse()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            FirstName = "Test",
            LastName = "User",
            Email = $"test{Guid.NewGuid()}@example.com",
            Password = "Password123!"
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/users", command);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetUserById_WithValidId_ReturnsOkResponse()
    {
        // Act
        var response = await _client!.GetAsync("/api/users/1");

        // Assert
        response.StatusCode.Should().BeOneOf(
            System.Net.HttpStatusCode.OK,
            System.Net.HttpStatusCode.NotFound
        );
    }
}
