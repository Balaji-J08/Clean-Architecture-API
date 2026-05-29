namespace CleanArchitectureAPI.Presentation.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using CleanArchitectureAPI.Application.Features.Users.Commands;
using CleanArchitectureAPI.Application.Features.Users.Queries;
using CleanArchitectureAPI.Application.DTOs;

/// <summary>
/// Users API Controller
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class UsersController : BaseController
{
    public UsersController(IMediator mediator, ILogger<UsersController> logger)
        : base(mediator, logger)
    {
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var userId = await _mediator.Send(command, cancellationToken);
            _logger.LogInformation($"User created with ID: {userId}");
            return CreatedAtAction(nameof(GetUserById), new { id = userId }, new { id = userId });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating user: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetUserByIdQuery(id);
            var user = await _mediator.Send(query, cancellationToken);
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving user: {ex.Message}");
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UserDto>))]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetAllUsersQuery();
            var users = await _mediator.Send(query, cancellationToken);
            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error retrieving users: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
    }
}
