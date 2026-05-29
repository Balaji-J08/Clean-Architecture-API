namespace CleanArchitectureAPI.Application.Exceptions;

/// <summary>
/// Exception thrown when an entity is not found
/// </summary>
public class EntityNotFoundException : ApplicationException
{
    public EntityNotFoundException(string message) : base(message) { }
    public EntityNotFoundException(string entityName, int id) 
        : base($"{entityName} with ID {id} was not found.") { }
}
