namespace CleanArchitectureAPI.Application.Features.Users.Queries;

using MediatR;
using CleanArchitectureAPI.Application.DTOs;

/// <summary>
/// Query to get a user by ID
/// </summary>
public class GetUserByIdQuery : IRequest<UserDto>
{
    public int Id { get; set; }

    public GetUserByIdQuery(int id)
    {
        Id = id;
    }
}
