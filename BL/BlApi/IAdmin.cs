namespace BlApi;

/// <summary>
/// Business logic service interface for administrative operations.
/// Provides system configuration, database management, and clock control.
/// </summary>
public interface IAdmin
{
    /// <summary>
    /// Resets the entire database to empty state (clears all data).
    /// </summary>
    /// <param name="requesterId">ID of user performing the reset (must be admin)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    void ResetDB(int requesterId);

    /// <summary>
    /// Initializes the database with sample data for testing/demonstration.
    /// </summary>
    /// <param name="requesterId">ID of user performing initialization (must be admin)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    void InitializeDB(int requesterId);

    /// <summary>
    /// Retrieves the current system clock value.
    /// </summary>
    /// <param name="requesterId">ID of user requesting clock (any authenticated user)</param>
    /// <returns>Current system DateTime</returns>
    DateTime GetClock(int requesterId);

    /// <summary>
    /// Advances the system clock by the specified time unit.
    /// Triggers periodic updates (courier inactivity checks, etc.).
    /// </summary>
    /// <param name="requesterId">ID of user advancing the clock (must be admin)</param>
    /// <param name="timeUnit">Unit of time to advance (Minute, Hour, Day, Week)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    void AdvanceClock(int requesterId, BO.TimeUnit timeUnit);

    /// <summary>
    /// Retrieves all current configuration values for the system.
    /// </summary>
    /// <param name="requesterId">ID of user requesting configuration (any authenticated user)</param>
    /// <returns>Configuration object with all current settings</returns>
    BO.Config GetConfig(int requesterId);

    /// <summary>
    /// Updates system configuration values (only changed values are applied).
    /// </summary>
    /// <param name="requesterId">ID of user updating configuration (must be admin)</param>
    /// <param name="config">Configuration object with new values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when configuration values are invalid</exception>
    void SetConfig(int requesterId, BO.Config config);

    /// <summary>
    /// Gets a specific configuration variable value.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the variable (must be admin)</param>
    /// <param name="configVarName">Name of the configuration variable</param>
    /// <returns>Value of the configuration variable as object</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    object GetConfigVariable(int requesterId, BO.ConfigVariable configVarName);

    /// <summary>
    /// Sets a specific configuration variable value.
    /// </summary>
    /// <param name="requesterId">ID of user setting the variable (must be admin)</param>
    /// <param name="configVarName">Name of the configuration variable</param>
    /// <param name="value">New value for the configuration variable</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when value is invalid for the variable</exception>
    void SetConfigVariable(int requesterId, BO.ConfigVariable configVarName, object value);

    #region Stage 5 - Observer Methods
    
    /// <summary>
    /// Register observer for changes in system configuration
    /// </summary>
    /// <param name="configObserver">Observer method to be called when configuration changes</param>
    void AddConfigObserver(Action configObserver);
    
    /// <summary>
    /// Unregister observer for changes in system configuration
    /// </summary>
    /// <param name="configObserver">Observer method to be removed</param>
    void RemoveConfigObserver(Action configObserver);
    
    /// <summary>
    /// Register observer for changes in system clock
    /// </summary>
    /// <param name="clockObserver">Observer method to be called when clock advances</param>
    void AddClockObserver(Action clockObserver);
    
    /// <summary>
    /// Unregister observer for changes in system clock
    /// </summary>
    /// <param name="clockObserver">Observer method to be removed</param>
    void RemoveClockObserver(Action clockObserver);
    
    #endregion Stage 5
}
