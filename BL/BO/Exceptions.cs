namespace BO;

/// <summary>
/// Base exception type for business logic errors.
/// </summary>
[Serializable]
public class BlException : Exception
{
    /// <summary>
    /// Initializes a new instance of the exception with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the exception with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="innerException">Inner exception.</param>
    public BlException(string message, Exception innerException) : base(message, innerException) { }
}

#region Entity-Related Exceptions

/// <summary>
/// Exception for a missing entity.
/// </summary>
[Serializable]
public class BlDoesNotExistException : BlException
{
    /// <summary>
    /// Entity id.
    /// </summary>
    public int EntityId { get; }

    /// <summary>
    /// Entity type.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance with entity id and type.
    /// </summary>
    /// <param name="id">Entity id.</param>
    /// <param name="entityType">Entity type.</param>
    public BlDoesNotExistException(int id, Type entityType)
        : base($"{entityType.Name} with ID {id} does not exist.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance with entity id, type, and inner exception.
    /// </summary>
    /// <param name="id">Entity id.</param>
    /// <param name="entityType">Entity type.</param>
    /// <param name="inner">Inner exception.</param>
    public BlDoesNotExistException(int id, Type entityType, Exception inner)
        : base($"{entityType.Name} with ID {id} does not exist.", inner)
    {
        EntityId = id;
        EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlDoesNotExistException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlDoesNotExistException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Exception for an entity that already exists.
/// </summary>
[Serializable]
public class BlAlreadyExistsException : BlException
{
    /// <summary>
    /// Entity id.
    /// </summary>
    public int EntityId { get; }

    /// <summary>
    /// Entity type.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance with entity id and type.
    /// </summary>
    /// <param name="id">Entity id.</param>
    /// <param name="entityType">Entity type.</param>
    public BlAlreadyExistsException(int id, Type entityType)
        : base($"{entityType.Name} with ID {id} already exists.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance with entity id, type, and inner exception.
    /// </summary>
    /// <param name="id">Entity id.</param>
    /// <param name="entityType">Entity type.</param>
    /// <param name="inner">Inner exception.</param>
    public BlAlreadyExistsException(int id, Type entityType, Exception inner)
        : base($"{entityType.Name} with ID {id} already exists.", inner)
    {
        EntityId = id;
        EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlAlreadyExistsException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlAlreadyExistsException(string message, Exception inner) : base(message, inner) { }
}

#endregion

#region Internal BL Logic Exceptions

/// <summary>
/// Exception for invalid arguments in business logic.
/// </summary>
[Serializable]
public class BlInvalidArgumentException : BlException
{
    /// <summary>
    /// Initializes a new instance with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlInvalidArgumentException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlInvalidArgumentException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Exception for a null property value.
/// </summary>
[Serializable]
public class BlNullPropertyException : BlException
{
    /// <summary>
    /// Property name.
    /// </summary>
    public string? PropertyName { get; }

    /// <summary>
    /// Initializes a new instance with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlNullPropertyException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance with a property name and entity type.
    /// </summary>
    /// <param name="propertyName">Property name.</param>
    /// <param name="entityType">Entity type.</param>
    public BlNullPropertyException(string propertyName, Type entityType)
        : base($"Property '{propertyName}' of {entityType.Name} cannot be null.")
    {
        PropertyName = propertyName;
    }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="innerException">Inner exception.</param>
    public BlNullPropertyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception for an invalid business operation.
/// </summary>
[Serializable]
public class BlInvalidOperationException : BlException
{
    /// <summary>
    /// Initializes a new instance with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlInvalidOperationException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlInvalidOperationException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Exception for a business operation that is not supported.
/// </summary>
[Serializable]
public class BlOperationNotSupportedException : BlException
{
    /// <summary>
    /// Initializes a new instance with a message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlOperationNotSupportedException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlOperationNotSupportedException(string message, Exception inner) : base(message, inner) { }
}

#endregion

#region Authentication & Authorization Exceptions

/// <summary>
/// Exception for invalid login credentials.
/// </summary>
[Serializable]
public class BlInvalidCredentialsException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlInvalidCredentialsException(string message = "Invalid credentials provided.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlInvalidCredentialsException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Exception for an inactive user account.
/// </summary>
[Serializable]
public class BlUserInactiveException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlUserInactiveException(string message = "User account is inactive.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlUserInactiveException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Exception for a missing authorization.
/// </summary>
[Serializable]
public class BlAuthorizationException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlAuthorizationException(string message = "User is not authorized to perform this operation.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlAuthorizationException(string message, Exception inner)
        : base(message, inner) { }
}

#endregion

#region Domain-Specific Business Logic Exceptions

/// <summary>
/// Exception for a busy courier.
/// </summary>
[Serializable]
public class BlCourierBusyException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlCourierBusyException(string message = "Courier is currently busy with an active delivery.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlCourierBusyException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Exception for a courier that has delivery history.
/// </summary>
[Serializable]
public class BlCourierHasHistoryException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlCourierHasHistoryException(string message = "Cannot delete courier with existing delivery history.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlCourierHasHistoryException(string message, Exception inner)
        : base(message, inner) { }
}

/// <summary>
/// Exception for an invalid or unresolvable address.
/// </summary>
[Serializable]
public class BlInvalidAddressException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlInvalidAddressException(string message = "Address could not be geocoded or is invalid.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="innerException">Inner exception.</param>
    public BlInvalidAddressException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception for an order that cannot be updated.
/// </summary>
[Serializable]
public class BlOrderCannotBeUpdatedException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlOrderCannotBeUpdatedException(string message = "Order cannot be updated in its current status.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlOrderCannotBeUpdatedException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Exception for an order that is not available.
/// </summary>
[Serializable]
public class BlOrderNotAvailableException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlOrderNotAvailableException(string message = "Order is not available for delivery.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlOrderNotAvailableException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Exception for a failed distance calculation.
/// </summary>
[Serializable]
public class BlDistanceCalculationFailedException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlDistanceCalculationFailedException(string message = "Failed to calculate route distance.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="innerException">Inner exception.</param>
    public BlDistanceCalculationFailedException(string message, Exception innerException)
        : base(message, innerException) { }
}

#endregion

#region Stage 7 - Simulator Exceptions

/// <summary>
/// Exception for an operation that is temporarily unavailable.
/// </summary>
[Serializable]
public class BlTemporaryNotAvailableException : BlException
{
    /// <summary>
    /// Initializes a new instance with an optional message.
    /// </summary>
    /// <param name="message">Error message.</param>
    public BlTemporaryNotAvailableException(string message = "Operation temporarily unavailable.")
        : base(message) { }

    /// <summary>
    /// Initializes a new instance with a message and inner exception.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="inner">Inner exception.</param>
    public BlTemporaryNotAvailableException(string message, Exception inner) : base(message, inner) { }
}

#endregion
