using System;

namespace DO;

/// <summary>
/// Base exception for all DAL exceptions
/// </summary>
public class DalException : Exception
{
    public DalException(string message) : base(message) { }
    public DalException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Thrown when attempting to create an entity that already exists
/// </summary>
public class DalAlreadyExistsException : DalException
{
    public DalAlreadyExistsException(string message) : base(message) { }
}

/// <summary>
/// Thrown when attempting to access an entity that does not exist
/// </summary>
public class DalDoesNotExistException : DalException
{
    public DalDoesNotExistException(string message) : base(message) { }
}

/// <summary>
/// Thrown for invalid arguments or data
/// </summary>
public class DalInvalidArgumentException : DalException
{
    public DalInvalidArgumentException(string message) : base(message) { }
}
