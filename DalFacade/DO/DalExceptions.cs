namespace DO;

using System;
using System.Runtime.Serialization;

/// <summary>
/// Represents the base exception type for all data access layer errors.
/// </summary>
/// <remarks>
/// Serves as the foundation for domain-specific exception types thrown by DAL operations.
/// All custom DAL exceptions inherit from this class to provide a unified exception hierarchy.
/// </remarks>
[Serializable]
public class DalException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DalException"/> class.
    /// </summary>
    public DalException()
    {
    }

  /// <summary>
    /// Initializes a new instance of the <see cref="DalException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public DalException(string message)
        : base(message)
    {
    }

/// <summary>
    /// Initializes a new instance of the <see cref="DalException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The <see cref="SerializationInfo"/> that holds the serialized object data.</param>
    /// <param name="context">The <see cref="StreamingContext"/> that contains contextual information about the source or destination.</param>
    protected DalException(SerializationInfo info, StreamingContext context)
   : base(info, context)
    {
    }
}

/// <summary>
/// Represents errors that occur when attempting to create an entity that already exists in the data source.
/// </summary>
/// <remarks>
/// This exception is thrown during Create operations when an entity with the same identifier
/// is already present in the data store, preventing duplicate entries.
/// </remarks>
[Serializable]
public class DalAlreadyExistsException : DalException
{
    /// <summary>
    /// Gets the identifier of the entity that already exists.
    /// </summary>
    public int EntityId { get; }

    /// <summary>
  /// Gets the type of the entity that already exists.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalAlreadyExistsException"/> class
    /// with the specified entity identifier and type.
    /// </summary>
    /// <param name="id">The identifier of the entity that already exists.</param>
    /// <param name="entityType">The type of the entity.</param>
    public DalAlreadyExistsException(int id, Type entityType)
        : base($"Entity of type {entityType.Name} with ID={id} already exists.")
    {
        EntityId = id;
      EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalAlreadyExistsException"/> class
    /// with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public DalAlreadyExistsException(string message)
  : base(message)
    {
    EntityId = 0;
        EntityType = typeof(object);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalAlreadyExistsException"/> class
    /// with a specified error message and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DalAlreadyExistsException(string message, Exception innerException)
: base(message, innerException)
    {
      EntityId = 0;
        EntityType = typeof(object);
 }

    /// <summary>
/// Initializes a new instance of the <see cref="DalAlreadyExistsException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The <see cref="SerializationInfo"/> that holds the serialized object data.</param>
    /// <param name="context">The <see cref="StreamingContext"/> that contains contextual information.</param>
    protected DalAlreadyExistsException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
 EntityId = info.GetInt32(nameof(EntityId));
        EntityType = (Type?)info.GetValue(nameof(EntityType), typeof(Type)) ?? typeof(object);
    }

    /// <summary>
    /// Sets the <see cref="SerializationInfo"/> with information about the exception.
    /// </summary>
    /// <param name="info">The <see cref="SerializationInfo"/> that holds the serialized object data.</param>
    /// <param name="context">The <see cref="StreamingContext"/> that contains contextual information.</param>
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(EntityId), EntityId);
 info.AddValue(nameof(EntityType), EntityType);
    }
}

/// <summary>
/// Represents errors that occur when a requested entity cannot be found in the data source.
/// </summary>
/// <remarks>
/// This exception is thrown during Read, Update, or Delete operations when the specified entity
/// identifier does not match any existing record in the data store.
/// </remarks>
[Serializable]
public class DalDoesNotExistException : DalException
{
    /// <summary>
    /// Gets the identifier of the entity that was not found.
    /// </summary>
    public int EntityId { get; }

    /// <summary>
    /// Gets the type of the entity that was not found.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalDoesNotExistException"/> class
    /// with the specified entity identifier and type.
    /// </summary>
    /// <param name="id">The identifier of the entity that was not found.</param>
    /// <param name="entityType">The type of the entity.</param>
    public DalDoesNotExistException(int id, Type entityType)
      : base($"Entity of type {entityType.Name} with ID={id} was not found.")
    {
  EntityId = id;
 EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalDoesNotExistException"/> class
    /// with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public DalDoesNotExistException(string message)
        : base(message)
    {
        EntityId = 0;
 EntityType = typeof(object);
  }

    /// <summary>
 /// Initializes a new instance of the <see cref="DalDoesNotExistException"/> class
    /// with a specified error message and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DalDoesNotExistException(string message, Exception innerException)
   : base(message, innerException)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalDoesNotExistException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The <see cref="SerializationInfo"/> that holds the serialized object data.</param>
    /// <param name="context">The <see cref="StreamingContext"/> that contains contextual information.</param>
    protected DalDoesNotExistException(SerializationInfo info, StreamingContext context)
      : base(info, context)
    {
        EntityId = info.GetInt32(nameof(EntityId));
        EntityType = (Type?)info.GetValue(nameof(EntityType), typeof(Type)) ?? typeof(object);
    }

    /// <summary>
    /// Sets the <see cref="SerializationInfo"/> with information about the exception.
    /// </summary>
/// <param name="info">The <see cref="SerializationInfo"/> that holds the serialized object data.</param>
    /// <param name="context">The <see cref="StreamingContext"/> that contains contextual information.</param>
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
      base.GetObjectData(info, context);
        info.AddValue(nameof(EntityId), EntityId);
        info.AddValue(nameof(EntityType), EntityType);
    }
}

/// <summary>
/// Represents errors that occur when invalid arguments are supplied to DAL operations.
/// </summary>
/// <remarks>
/// This exception is used for technical validation failures such as null parameters,
/// invalid formats, or constraint violations. It does not handle business logic validation.
/// </remarks>
[Serializable]
public class DalInvalidArgumentException : DalException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DalInvalidArgumentException"/> class
    /// with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public DalInvalidArgumentException(string message)
        : base(message)
  {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalInvalidArgumentException"/> class.
    /// </summary>
    public DalInvalidArgumentException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalInvalidArgumentException"/> class
    /// with a specified error message and a reference to the inner exception.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public DalInvalidArgumentException(string message, Exception innerException)
     : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DalInvalidArgumentException"/> class with serialized data.
    /// </summary>
    /// <param name="info">The <see cref="SerializationInfo"/> that holds the serialized object data.</param>
    /// <param name="context">The <see cref="StreamingContext"/> that contains contextual information.</param>
    protected DalInvalidArgumentException(SerializationInfo info, StreamingContext context)
  : base(info, context)
    {
 }
}
