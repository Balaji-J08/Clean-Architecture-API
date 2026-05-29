namespace CleanArchitectureAPI.Application.Features.Users.Queries;

using MediatR;
using CleanArchitectureAPI.Application.DTOs;

/// <summary>
/// Query to get all users
/// </summary>
public class GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
{
}
