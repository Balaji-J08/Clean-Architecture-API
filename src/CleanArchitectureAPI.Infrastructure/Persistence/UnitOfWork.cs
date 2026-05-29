namespace CleanArchitectureAPI.Infrastructure.Persistence;

using Microsoft.Extensions.Logging;
using CleanArchitectureAPI.Application.Interfaces;

/// <summary>
/// Unit of Work implementation
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;

    public UnitOfWork(ApplicationDbContext context, ILogger<UnitOfWork> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Changes saved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error saving changes: {ex.Message}");
            throw;
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.BeginTransactionAsync(cancellationToken);
        _logger.LogInformation("Transaction started.");
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Database.CommitTransactionAsync(cancellationToken);
            _logger.LogInformation("Transaction committed.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error committing transaction: {ex.Message}");
            throw;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Database.RollbackTransactionAsync(cancellationToken);
            _logger.LogInformation("Transaction rolled back.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error rolling back transaction: {ex.Message}");
            throw;
        }
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
