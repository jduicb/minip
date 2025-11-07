namespace DO;

using System;
using System.Runtime.Serialization;

/// <summary>
/// Base type for custom DAL exceptions.
/// </summary>
[Serializable]
public class DalException : Exception
{
    public DalException()
    {
    }

    public DalException(string message)
        : base(message)
    {
    }

    public DalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    protected DalException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}

/// <summary>
/// Represents errors that occur when attempting to create an entity that already exists.
/// </summary>
[Serializable]
public class DalAlreadyExistsException : DalException
{
    public int EntityId { get; }
    public Type EntityType { get; }

    public DalAlreadyExistsException(int id, Type entityType)
        : base($"Entity of type {entityType.Name} with ID={id} already exists.")
    {
        EntityId = id;
        EntityType = entityType;
    }

    public DalAlreadyExistsException(string message)
        : base(message)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    public DalAlreadyExistsException(string message, Exception innerException)
        : base(message, innerException)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    protected DalAlreadyExistsException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
        EntityId = info.GetInt32(nameof(EntityId));
        EntityType = (Type?)info.GetValue(nameof(EntityType), typeof(Type)) ?? typeof(object);
    }

    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(EntityId), EntityId);
        info.AddValue(nameof(EntityType), EntityType);
    }
}

/// <summary>
/// Represents errors that occur when an entity could not be found in the data source.
/// </summary>
[Serializable]
public class DalDoesNotExistException : DalException
{
    public int EntityId { get; }
    public Type EntityType { get; }

    public DalDoesNotExistException(int id, Type entityType)
      : base($"Entity of type {entityType.Name} with ID={id} was not found.")
    {
  EntityId = id;
        EntityType = entityType;
    }

    public DalDoesNotExistException(string message)
        : base(message)
    {
        EntityId = 0;
        EntityType = typeof(object);
  }

    public DalDoesNotExistException(string message, Exception innerException)
   : base(message, innerException)
    {
        EntityId = 0;
        EntityType = typeof(object);
    }

    protected DalDoesNotExistException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
        EntityId = info.GetInt32(nameof(EntityId));
        EntityType = (Type?)info.GetValue(nameof(EntityType), typeof(Type)) ?? typeof(object);
    }

    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
      base.GetObjectData(info, context);
        info.AddValue(nameof(EntityId), EntityId);
        info.AddValue(nameof(EntityType), EntityType);
    }
}

/// <summary>
/// Represents errors that occur when invalid arguments are supplied to the DAL (technical checks only, not business validation).
/// </summary>
[Serializable]
public class DalInvalidArgumentException : DalException
{
 public DalInvalidArgumentException(string message)
        : base(message)
    {
    }

  public DalInvalidArgumentException()
    {
    }

    public DalInvalidArgumentException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    protected DalInvalidArgumentException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
}
