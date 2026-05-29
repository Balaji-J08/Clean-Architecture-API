namespace CleanArchitectureAPI.Application.Features.Users.Commands;

using MediatR;
using CleanArchitectureAPI.Domain.Enums;

/// <summary>
/// Command to create a new user
/// </summary>
public class CreateUserCommand : IRequest<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
}
