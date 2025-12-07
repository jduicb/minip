namespace BO;

/// <summary>
/// Base exception class for all Business Logic layer exceptions.
/// All BL exceptions inherit from this class.
/// </summary>
[Serializable]
public class BlException : Exception
{
    public BlException(string message) : base(message) { }
    public BlException(string message, Exception innerException) : base(message, innerException) { }
}

#region Entity-Related Exceptions

/// <summary>
/// Thrown when a requested entity does not exist in the system.
/// </summary>
[Serializable]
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
    public BlDoesNotExistException(int id, Type entityType, Exception inner)
        : base($"{entityType.Name} with ID {id} does not exist.", inner)
    {
        EntityId = id;
        EntityType = entityType;
    }
    public BlDoesNotExistException(string message) : base(message) { }
    public BlDoesNotExistException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when an entity with the same identifier already exists.
/// </summary>
[Serializable]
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
    public BlAlreadyExistsException(int id, Type entityType, Exception inner)
        : base($"{entityType.Name} with ID {id} already exists.", inner)
    {
        EntityId = id;
        EntityType = entityType;
    }
    public BlAlreadyExistsException(string message) : base(message) { }
    public BlAlreadyExistsException(string message, Exception inner) : base(message, inner) { }
}

#endregion

#region Internal BL Logic Exceptions

/// <summary>
/// Thrown when invalid arguments are provided to a business logic operation.
/// Used for general validation failures.
/// </summary>
[Serializable]
public class BlInvalidArgumentException : BlException
{
    public BlInvalidArgumentException(string message) : base(message) { }
    public BlInvalidArgumentException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when a property has a null value when it shouldn't be null.
/// </summary>
[Serializable]
public class BlNullPropertyException : BlException
{
    public string? PropertyName { get; }

    public BlNullPropertyException(string message) : base(message) { }
    public BlNullPropertyException(string propertyName, Type entityType)
        : base($"Property '{propertyName}' of {entityType.Name} cannot be null.")
    {
        PropertyName = propertyName;
    }
    public BlNullPropertyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Thrown when an invalid operation is attempted.
/// </summary>
[Serializable]
public class BlInvalidOperationException : BlException
{
    public BlInvalidOperationException(string message) : base(message) { }
    public BlInvalidOperationException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when an operation is not supported by the business logic.
/// </summary>
[Serializable]
public class BlOperationNotSupportedException : BlException
{
    public BlOperationNotSupportedException(string message) : base(message) { }
    public BlOperationNotSupportedException(string message, Exception inner) : base(message, inner) { }
}

#endregion

#region Authentication & Authorization Exceptions

/// <summary>
/// Thrown when invalid credentials are provided during login.
/// </summary>
[Serializable]
public class BlInvalidCredentialsException : BlException
{
    public BlInvalidCredentialsException(string message = "Invalid credentials provided.")
        : base(message) { }
    public BlInvalidCredentialsException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Thrown when a user account is inactive.
/// </summary>
[Serializable]
public class BlUserInactiveException : BlException
{
    public BlUserInactiveException(string message = "User account is inactive.")
        : base(message) { }
    public BlUserInactiveException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Thrown when a user lacks authorization to perform an operation.
/// </summary>
[Serializable]
public class BlAuthorizationException : BlException
{
    public BlAuthorizationException(string message = "User is not authorized to perform this operation.")
        : base(message) { }
    public BlAuthorizationException(string message, Exception inner)
        : base(message, inner) { }
}

#endregion

#region Domain-Specific Business Logic Exceptions

/// <summary>
/// Thrown when a courier is busy with an active delivery and cannot perform the requested operation.
/// </summary>
[Serializable]
public class BlCourierBusyException : BlException
{
    public BlCourierBusyException(string message = "Courier is currently busy with an active delivery.")
        : base(message) { }
    public BlCourierBusyException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Thrown when attempting to delete a courier with delivery history.
/// </summary>
[Serializable]
public class BlCourierHasHistoryException : BlException
{
    public BlCourierHasHistoryException(string message = "Cannot delete courier with existing delivery history.")
        : base(message) { }
    public BlCourierHasHistoryException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Thrown when an invalid or unresolvable address is provided.
/// </summary>
[Serializable]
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
[Serializable]
public class BlOrderCannotBeUpdatedException : BlException
{
    public BlOrderCannotBeUpdatedException(string message = "Order cannot be updated in its current status.")
        : base(message) { }
    public BlOrderCannotBeUpdatedException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when an order is not available for selection.
/// </summary>
[Serializable]
public class BlOrderNotAvailableException : BlException
{
    public BlOrderNotAvailableException(string message = "Order is not available for delivery.")
        : base(message) { }
    public BlOrderNotAvailableException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when distance calculation via external API fails.
/// </summary>
[Serializable]
public class BlDistanceCalculationFailedException : BlException
{
    public BlDistanceCalculationFailedException(string message = "Failed to calculate route distance.")
        : base(message) { }
    public BlDistanceCalculationFailedException(string message, Exception innerException)
        : base(message, innerException) { }
}

#endregion
#region Stage 7 - Simulator Exceptions

/// <summary>
/// Thrown when an operation cannot be performed because the simulator is running.
/// Prepared for Stage 7 - concurrent simulation environment.
/// </summary>
[Serializable]
public class BlTemporaryNotAvailableException : BlException
{
    public BlTemporaryNotAvailableException(string message = "Operation temporarily unavailable.")
        : base(message) { }
    public BlTemporaryNotAvailableException(string message, Exception inner) : base(message, inner) { }
}

#endregion
