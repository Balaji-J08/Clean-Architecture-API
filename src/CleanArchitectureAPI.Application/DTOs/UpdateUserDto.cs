namespace CleanArchitectureAPI.Application.DTOs;

using CleanArchitectureAPI.Domain.Enums;

/// <summary>
/// Update User Data Transfer Object
/// </summary>
public class UpdateUserDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
