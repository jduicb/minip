namespace BO;

/// <summary>
/// Base exception class for all Business Logic layer exceptions.
/// </summary>
public class BlException : Exception
{
    public BlException(string message) : base(message) { }
    public BlException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Thrown when invalid credentials are provided during login.
/// </summary>
public class BlInvalidCredentialsException : BlException
{
    public BlInvalidCredentialsException(string message = "Invalid credentials provided.") 
        : base(message) { }
}

/// <summary>
/// Thrown when a user account is inactive.
/// </summary>
public class BlUserInactiveException : BlException
{
    public BlUserInactiveException(string message = "User account is inactive.") 
        : base(message) { }
}

/// <summary>
/// Thrown when a user lacks authorization to perform an operation.
/// </summary>
public class BlAuthorizationException : BlException
{
    public BlAuthorizationException(string message = "User is not authorized to perform this operation.") 
        : base(message) { }
}

/// <summary>
/// Thrown when a requested entity does not exist in the system.
/// </summary>
public class BlDoesNotExistException : BlException
{
    public int EntityId { get; }
    public Type EntityType { get; }

    public BlDoesNotExistException(int id, Type entityType) 
        : base($"{entityType.Name} with ID {id} does not exist.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    public BlDoesNotExistException(string message) : base(message) { }
}

/// <summary>
/// Thrown when an entity with the same identifier already exists.
/// </summary>
public class BlAlreadyExistsException : BlException
{
    public int EntityId { get; }
    public Type EntityType { get; }

    public BlAlreadyExistsException(int id, Type entityType) 
        : base($"{entityType.Name} with ID {id} already exists.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    public BlAlreadyExistsException(string message) : base(message) { }
}

/// <summary>
/// Thrown when invalid arguments are provided to a business logic operation.
/// </summary>
public class BlInvalidArgumentException : BlException
{
    public BlInvalidArgumentException(string message) : base(message) { }
}

/// <summary>
/// Thrown when a courier is busy with an active delivery and cannot perform the requested operation.
/// </summary>
public class BlCourierBusyException : BlException
{
    public BlCourierBusyException(string message = "Courier is currently busy with an active delivery.") 
        : base(message) { }
}

/// <summary>
/// Thrown when attempting to delete a courier with delivery history.
/// </summary>
public class BlCourierHasHistoryException : BlException
{
    public BlCourierHasHistoryException(string message = "Cannot delete courier with existing delivery history.") 
        : base(message) { }
}

/// <summary>
/// Thrown when an invalid or unresolvable address is provided.
/// </summary>
public class BlInvalidAddressException : BlException
{
    public BlInvalidAddressException(string message = "Address could not be geocoded or is invalid.") 
        : base(message) { }
    
    public BlInvalidAddressException(string message, Exception innerException) 
        : base(message, innerException) { }
}

/// <summary>
/// Thrown when attempting to update an order that cannot be modified.
/// </summary>
public class BlOrderCannotBeUpdatedException : BlException
{
    public BlOrderCannotBeUpdatedException(string message = "Order cannot be updated in its current status.") 
        : base(message) { }
}

/// <summary>
/// Thrown when an invalid operation is attempted (e.g., finishing an already finished delivery).
/// </summary>
public class BlInvalidOperationException : BlException
{
    public BlInvalidOperationException(string message) : base(message) { }
}

/// <summary>
/// Thrown when an operation is not supported by the business logic.
/// </summary>
public class BlOperationNotSupportedException : BlException
{
    public BlOperationNotSupportedException(string message) : base(message) { }
}

/// <summary>
/// Thrown when an order is not available for selection (already assigned or closed).
/// </summary>
public class BlOrderNotAvailableException : BlException
{
    public BlOrderNotAvailableException(string message = "Order is not available for delivery.") 
        : base(message) { }
}

/// <summary>
/// Thrown when distance calculation via external API fails.
/// </summary>
public class BlDistanceCalculationFailedException : BlException
{
    public BlDistanceCalculationFailedException(string message = "Failed to calculate route distance.") 
        : base(message) { }
    
    public BlDistanceCalculationFailedException(string message, Exception innerException) 
        : base(message, innerException) { }
}

/// <summary>
/// Thrown when an operation cannot be performed because the simulator is running.
/// (Prepared for Stage 7)
/// </summary>
public class BlTemporaryNotAvailableException : BlException
{
    public BlTemporaryNotAvailableException(string message = "Operation temporarily unavailable.") 
        : base(message) { }
}
