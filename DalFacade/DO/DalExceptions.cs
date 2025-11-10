namespace DO;

using System;
using System.Runtime.Serialization;

/// <summary>
/// Represents the base exception thrown for DAL-only failures.
/// </summary>
[Serializable]
public class DalException : Exception
{
    /// <summary>
    /// Initializes a new instance of the exception.
    /// </summary>
    public DalException()
    {
    }

    /// <summary>
    /// Initializes a new instance with the provided error message.
    /// </summary>
    /// <param name="message">Describes the DAL failure.</param>
    public DalException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance with the provided message and inner exception.
    /// </summary>
    /// <param name="message">Describes the DAL failure.</param>
    /// <param name="innerException">Inner exception that triggered this DAL error.</param>
    public DalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance from serialization data.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    protected DalException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}

/// <summary>
/// Indicates that a DAL Create operation attempted to store an existing entity.
/// </summary>
[Serializable]
public class DalAlreadyExistsException : DalException
{
    /// <summary>
    /// Gets the identifier of the conflicting entity.
    /// </summary>
    public int EntityId { get; }

    /// <summary>
    /// Gets the type of the conflicting entity.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance describing the conflicting entity.
    /// </summary>
    /// <param name="id">Identifier that already exists in the DAL store.</param>
    /// <param name="entityType">Type of the conflicting entity.</param>
    public DalAlreadyExistsException(int id, Type entityType)
        : base($"Entity of type {entityType.Name} with ID={id} already exists.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance with a custom message.
    /// </summary>
    /// <param name="message">Custom explanation of the Create conflict.</param>
    public DalAlreadyExistsException(string message)
        : base(message)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    /// <summary>
    /// Initializes a new instance with a custom message and inner exception.
    /// </summary>
    /// <param name="message">Custom explanation of the Create conflict.</param>
    /// <param name="innerException">Inner exception that triggered the conflict.</param>
    public DalAlreadyExistsException(string message, Exception innerException)
        : base(message, innerException)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    /// <summary>
    /// Initializes a new instance from serialization data.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    protected DalAlreadyExistsException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
        EntityId = info.GetInt32(nameof(EntityId));
        EntityType = (Type?)info.GetValue(nameof(EntityType), typeof(Type)) ?? typeof(object);
    }

    /// <summary>
    /// Populates serialization data with the exception state.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(EntityId), EntityId);
        info.AddValue(nameof(EntityType), EntityType);
    }
}

/// <summary>
/// Indicates that a DAL Read, Update, or Delete operation targeted a missing entity.
/// </summary>
[Serializable]
public class DalDoesNotExistException : DalException
{
    /// <summary>
    /// Gets the identifier of the missing entity.
    /// </summary>
    public int EntityId { get; }

    /// <summary>
    /// Gets the type of the missing entity.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance describing the missing entity.
    /// </summary>
    /// <param name="id">Identifier that could not be found in the DAL store.</param>
    /// <param name="entityType">Type of the missing entity.</param>
    public DalDoesNotExistException(int id, Type entityType)
        : base($"Entity of type {entityType.Name} with ID={id} was not found.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    /// <summary>
    /// Initializes a new instance with a custom message.
    /// </summary>
    /// <param name="message">Custom explanation of the missing entity.</param>
    public DalDoesNotExistException(string message)
        : base(message)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    /// <summary>
    /// Initializes a new instance with a custom message and inner exception.
    /// </summary>
    /// <param name="message">Custom explanation of the missing entity.</param>
    /// <param name="innerException">Inner exception that triggered the missing-entity state.</param>
    public DalDoesNotExistException(string message, Exception innerException)
        : base(message, innerException)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    /// <summary>
    /// Initializes a new instance from serialization data.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    protected DalDoesNotExistException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
        EntityId = info.GetInt32(nameof(EntityId));
        EntityType = (Type?)info.GetValue(nameof(EntityType), typeof(Type)) ?? typeof(object);
    }

    /// <summary>
    /// Populates serialization data with the exception state.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(EntityId), EntityId);
        info.AddValue(nameof(EntityType), EntityType);
    }
}

/// <summary>
/// Indicates that a DAL operation received an invalid technical argument.
/// </summary>
[Serializable]
public class DalInvalidArgumentException : DalException
{
    /// <summary>
    /// Initializes a new instance with a descriptive message.
    /// </summary>
    /// <param name="message">Describes the invalid DAL argument.</param>
    public DalInvalidArgumentException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the exception.
    /// </summary>
    public DalInvalidArgumentException()
    {
    }

    /// <summary>
    /// Initializes a new instance with a descriptive message and inner exception.
    /// </summary>
    /// <param name="message">Describes the invalid DAL argument.</param>
    /// <param name="innerException">Inner exception that triggered the validation failure.</param>
    public DalInvalidArgumentException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance from serialization data.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    protected DalInvalidArgumentException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}

/// <summary>
/// Indicates that a DAL XML file operation failed during load or create.
/// </summary>
[Serializable]
public class DalXMLFileLoadCreateException : DalException
{
    /// <summary>
    /// Initializes a new instance of the exception.
    /// </summary>
    public DalXMLFileLoadCreateException()
 {
    }

    /// <summary>
    /// Initializes a new instance with a descriptive message.
    /// </summary>
    /// <param name="message">Describes the XML file load/create failure.</param>
    public DalXMLFileLoadCreateException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance with a descriptive message and inner exception.
    /// </summary>
    /// <param name="message">Describes the XML file load/create failure.</param>
    /// <param name="innerException">Inner exception that triggered the failure.</param>
    public DalXMLFileLoadCreateException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

  /// <summary>
    /// Initializes a new instance from serialization data.
    /// </summary>
    /// <param name="info">Serialization data describing the exception.</param>
    /// <param name="context">Serialization stream context.</param>
    protected DalXMLFileLoadCreateException(SerializationInfo info, StreamingContext context)
 : base(info, context)
    {
    }
}

