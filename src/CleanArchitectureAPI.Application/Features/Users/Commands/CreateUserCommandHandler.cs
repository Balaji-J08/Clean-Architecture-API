namespace CleanArchitectureAPI.Application.Features.Users.Commands;

using MediatR;
using Microsoft.Extensions.Logging;
using CleanArchitectureAPI.Application.Interfaces;
using CleanArchitectureAPI.Domain.Entities;

/// <summary>
/// Handler for CreateUserCommand
/// </summary>
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ILogger<CreateUserCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if user already exists
            var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingUser != null)
            {
                _logger.LogWarning($"User with email {request.Email} already exists.");
                throw new InvalidOperationException($"User with email {request.Email} already exists.");
            }

            // Create new user
            var user = new User(
                request.FirstName,
                request.LastName,
                request.Email,
                BCrypt.Net.BCrypt.HashPassword(request.Password),
                request.Role
            );

            // Add to repository
            await _userRepository.AddAsync(user, cancellationToken);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"User created successfully with ID: {user.Id}");

            return user.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating user: {ex.Message}");
            throw;
        }
    }
}
