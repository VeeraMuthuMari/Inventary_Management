namespace Inventory.Core.Exceptions;

public abstract class InventoryException : Exception
{
    protected InventoryException(string message) : base(message) { }
}

public sealed class ValidationException : InventoryException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.") => Errors = errors;

    public ValidationException(string message) : base(message) =>
        Errors = new Dictionary<string, string[]> { ["request"] = [message] };
}

public sealed class NotFoundException(string message) : InventoryException(message);
public sealed class BusinessException(string message) : InventoryException(message);
public sealed class DatabaseException(string message, Exception? innerException = null) : InventoryException(message)
{
    public Exception? InnerExceptionDetail { get; } = innerException;
}
public sealed class UnauthorizedException(string message = "Authentication is required.") : InventoryException(message);
