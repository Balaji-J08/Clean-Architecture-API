namespace CleanArchitectureAPI.Application.Interfaces;

using CleanArchitectureAPI.Domain.Entities;
using CleanArchitectureAPI.Domain.Enums;

/// <summary>
/// User repository interface
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default);
}
