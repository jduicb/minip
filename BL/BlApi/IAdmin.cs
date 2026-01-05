namespace BlApi;

/// <summary>
/// Business logic service interface for administrative operations.
/// Provides system configuration, database management, and clock control.
/// </summary>
public interface IAdmin
{
    /// <summary>
    /// Resets the entire database to empty state.
    /// </summary>
    /// <param name="requesterId">ID of user performing the reset.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    void ResetDB(int requesterId);

    /// <summary>
    /// Initializes the database with sample data for testing or demonstration.
    /// </summary>
    /// <param name="requesterId">ID of user performing initialization.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    void InitializeDB(int requesterId);

    /// <summary>
    /// Retrieves the current system clock value.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the clock.</param>
    /// <returns>
    /// Current system time.
    /// </returns>
    DateTime GetClock(int requesterId);

    /// <summary>
    /// Advances the system clock by the specified time unit.
    /// </summary>
    /// <param name="requesterId">ID of user advancing the clock.</param>
    /// <param name="timeUnit">Unit of time to advance.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    void AdvanceClock(int requesterId, BO.TimeUnit timeUnit);

    /// <summary>
    /// Retrieves all current configuration values for the system.
    /// </summary>
    /// <param name="requesterId">ID of user requesting configuration.</param>
    /// <returns>
    /// Configuration object with current settings.
    /// </returns>
    BO.Config GetConfig(int requesterId);

    /// <summary>
    /// Updates system configuration values.
    /// </summary>
    /// <param name="requesterId">ID of user updating configuration.</param>
    /// <param name="config">Configuration object with new values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when configuration values are invalid.</exception>
    void SetConfig(int requesterId, BO.Config config);

    /// <summary>
    /// Gets a specific configuration variable value.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the variable.</param>
    /// <param name="configVarName">Name of the configuration variable.</param>
    /// <returns>
    /// Value of the configuration variable.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    object GetConfigVariable(int requesterId, BO.ConfigVariable configVarName);

    /// <summary>
    /// Sets a specific configuration variable value.
    /// </summary>
    /// <param name="requesterId">ID of user setting the variable.</param>
    /// <param name="configVarName">Name of the configuration variable.</param>
    /// <param name="value">New value for the configuration variable.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when value is invalid for the variable.</exception>
    void SetConfigVariable(int requesterId, BO.ConfigVariable configVarName, object value);

    #region Stage 5 - Observer Methods

    /// <summary>
    /// Registers an observer for changes in system configuration.
    /// </summary>
    /// <param name="configObserver">Observer method to be called when configuration changes.</param>
    void AddConfigObserver(Action configObserver);

    /// <summary>
    /// Unregisters an observer for changes in system configuration.
    /// </summary>
    /// <param name="configObserver">Observer method to be removed.</param>
    void RemoveConfigObserver(Action configObserver);

    /// <summary>
    /// Registers an observer for changes in system clock.
    /// </summary>
    /// <param name="clockObserver">Observer method to be called when clock advances.</param>
    void AddClockObserver(Action clockObserver);

    /// <summary>
    /// Unregisters an observer for changes in system clock.
    /// </summary>
    /// <param name="clockObserver">Observer method to be removed.</param>
    void RemoveClockObserver(Action clockObserver);

    #endregion Stage 5

    #region Stage 7 - Simulator Methods

    /// <summary>
    /// Starts the delivery simulator with specified time interval.
    /// The simulator advances the system clock and triggers automatic delivery assignments.
    /// </summary>
    /// <param name="interval">Clock update interval in minutes.</param>
    /// <exception cref="BO.BlInvalidOperationException">Thrown when simulator is already running.</exception>
    void StartSimulator(int interval); //stage 7

    /// <summary>
    /// Stops the running delivery simulator.
    /// </summary>
    void StopSimulator(); //stage 7

    /// <summary>
    /// Gets whether the simulator is currently running.
    /// Used by UI to disable admin operations during simulation.
    /// </summary>
    /// <returns>True if simulator is running, false otherwise.</returns>
    bool IsSimulatorRunning(); //stage 7

    /// <summary>
    /// Registers an observer for changes in simulator state (start/stop).
    /// </summary>
    /// <param name="observer">Observer method to be called when simulator state changes.</param>
    void AddSimulatorStateObserver(Action observer); //stage 7

    /// <summary>
    /// Unregisters an observer for changes in simulator state.
    /// </summary>
    /// <param name="observer">Observer method to be removed.</param>
    void RemoveSimulatorStateObserver(Action observer); //stage 7

    #endregion Stage 7
}
