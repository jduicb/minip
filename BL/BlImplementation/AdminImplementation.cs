using BlApi;
using Helpers;

namespace BlImplementation;

/// <summary>
/// Implementation of administrative operations.
/// Provides system configuration, database management, and clock control.
/// This class serves as the bridge between the presentation layer and AdminManager helper class.
/// </summary>
internal class AdminImplementation : IAdmin
{
    /// <summary>
    /// Resets the entire database to empty state (clears all data).
    /// Requires admin privileges.
    /// </summary>
    /// <param name="requesterId">ID of user performing the reset (must be admin)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public void ResetDB(int requesterId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        AdminManager.ResetDB();
    }

    /// <summary>
    /// Initializes the database with sample data for testing/demonstration.
    /// Calls DalTest.Initialization.Do() to populate data.
    /// Requires admin privileges.
    /// </summary>
    /// <param name="requesterId">ID of user performing initialization (must be admin)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public void InitializeDB(int requesterId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        AdminManager.InitializeDB();
    }

    /// <summary>
    /// Retrieves the current system clock value.
    /// No authorization required - any user can view the clock.
    /// </summary>
    /// <param name="requesterId">ID of user requesting clock (any authenticated user)</param>
    /// <returns>Current system DateTime from IConfig.Clock</returns>
    public DateTime GetClock(int requesterId)
    {
        // No authorization needed - any user can view the clock
        return AdminManager.Now;
    }

    /// <summary>
    /// Advances the system clock by the specified time unit.
    /// Triggers periodic updates (courier inactivity checks, etc.) via AdminManager.UpdateClock.
    /// Requires admin privileges.
    /// </summary>
    /// <param name="requesterId">ID of user advancing the clock (must be admin)</param>
    /// <param name="timeUnit">Unit of time to advance (Minute, Hour, Day, Week)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when timeUnit is invalid</exception>
    public void AdvanceClock(int requesterId, BO.TimeUnit timeUnit)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        
        var newClock = timeUnit switch
        {
            BO.TimeUnit.Minute => AdminManager.Now.AddMinutes(1),
            BO.TimeUnit.Hour => AdminManager.Now.AddHours(1),
            BO.TimeUnit.Day => AdminManager.Now.AddDays(1),
            BO.TimeUnit.Week => AdminManager.Now.AddDays(7),
            BO.TimeUnit.Month => AdminManager.Now.AddMonths(1),
            BO.TimeUnit.Year => AdminManager.Now.AddYears(1),
            _ => throw new BO.BlInvalidArgumentException($"Invalid time unit: {timeUnit}")
        };

        AdminManager.UpdateClock(newClock);
    }

    /// <summary>
    /// Retrieves all current configuration values for the system.
    /// No authorization required - any user can view configuration.
    /// </summary>
    /// <param name="requesterId">ID of user requesting configuration (any authenticated user)</param>
    /// <returns>Configuration object with all current settings</returns>
    public BO.Config GetConfig(int requesterId)
    {
        // No authorization needed - any user can view configuration
        return AdminManager.GetConfig();
    }

    /// <summary>
    /// Updates system configuration values (only changed values are applied).
    /// Validates all configuration values before applying changes.
    /// Requires admin privileges.
    /// </summary>
    /// <param name="requesterId">ID of user updating configuration (must be admin)</param>
    /// <param name="config">Configuration object with new values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when configuration values are invalid</exception>
    public void SetConfig(int requesterId, BO.Config config)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        ValidateConfig(config);
        AdminManager.SetConfig(config);
    }

    /// <summary>
    /// Validates configuration values to ensure they meet business rules.
    /// All speed values must be positive.
    /// All time span values must be non-negative.
    /// Max delivery distance (if set) must be positive.
    /// </summary>
    /// <param name="config">Configuration to validate</param>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when any validation fails</exception>
    private static void ValidateConfig(BO.Config config)
    {
        if (config.AvgSpeedCar <= 0)
            throw new BO.BlInvalidArgumentException("Average speed for car must be positive");
        if (config.AvgSpeedBike <= 0)
            throw new BO.BlInvalidArgumentException("Average speed for motorcycle must be positive");
        if (config.AvgSpeedBicycle <= 0)
            throw new BO.BlInvalidArgumentException("Average speed for bicycle must be positive");
        if (config.AvgSpeedOnFoot <= 0)
            throw new BO.BlInvalidArgumentException("Average speed on foot must be positive");
        if (config.MaxDeliveryDistance.HasValue && config.MaxDeliveryDistance.Value <= 0)
            throw new BO.BlInvalidArgumentException("Maximum delivery distance must be positive");
        if (config.OrderTakingTime < TimeSpan.Zero)
            throw new BO.BlInvalidArgumentException("Order taking time cannot be negative");
        if (config.RiskRange < TimeSpan.Zero)
            throw new BO.BlInvalidArgumentException("Risk range cannot be negative");
        if (config.Inactivity < TimeSpan.Zero)
            throw new BO.BlInvalidArgumentException("Inactivity period cannot be negative");
    }

    /// <summary>
    /// Gets a specific configuration variable value.
    /// Maps ConfigVariable enum to the corresponding Config property.
    /// Requires admin privileges.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the variable (must be admin)</param>
    /// <param name="configVarName">Name of the configuration variable</param>
    /// <returns>Value of the configuration variable as object</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when configVarName is invalid</exception>
    public object GetConfigVariable(int requesterId, BO.ConfigVariable configVarName)
    {
        AdminManager.VerifyAdmin(requesterId);
        var config = AdminManager.GetConfig();

        return configVarName switch
        {
            BO.ConfigVariable.CompanyAddress => config.CompanyAddress ?? string.Empty,
            BO.ConfigVariable.MaxDeliveryDistance => config.MaxDeliveryDistance ?? 0.0,
            BO.ConfigVariable.AvgSpeedCar => config.AvgSpeedCar,
            BO.ConfigVariable.AvgSpeedMotorcycle => config.AvgSpeedBike, // Motorcycle maps to Bike in Config
            BO.ConfigVariable.AvgSpeedBicycle => config.AvgSpeedBicycle,
            BO.ConfigVariable.AvgSpeedFoot => config.AvgSpeedOnFoot,
            BO.ConfigVariable.RiskRange => config.RiskRange,
            BO.ConfigVariable.MaxDeliveryRange => config.OrderTakingTime,
            BO.ConfigVariable.InactivityRange => config.Inactivity,
            _ => throw new BO.BlInvalidArgumentException($"Invalid configuration variable: {configVarName}")
        };
    }

    /// <summary>
    /// Sets a specific configuration variable value.
    /// Validates the value according to the variable type before applying.
    /// Requires admin privileges.
    /// </summary>
    /// <param name="requesterId">ID of user setting the variable (must be admin)</param>
    /// <param name="configVarName">Name of the configuration variable</param>
    /// <param name="value">New value for the configuration variable</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when value is invalid for the variable</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when company address cannot be geocoded</exception>
    public void SetConfigVariable(int requesterId, BO.ConfigVariable configVarName, object value)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        
        var config = AdminManager.GetConfig();

        switch (configVarName)
        {
            case BO.ConfigVariable.CompanyAddress:
                string? address = value as string;
                if (!string.IsNullOrWhiteSpace(address))
                {
                    // Geocode the new company address and update coordinates
                    var (lat, lon) = Tools.GetCoordinates(address);
                    config.Latitude = lat;
                    config.Longitude = lon;
                }
                config.CompanyAddress = address;
                break;
            case BO.ConfigVariable.MaxDeliveryDistance:
                double maxDist = Convert.ToDouble(value);
                if (maxDist <= 0)
                    throw new BO.BlInvalidArgumentException("Maximum delivery distance must be positive");
                config.MaxDeliveryDistance = maxDist;
                break;
            case BO.ConfigVariable.AvgSpeedCar:
                double speedCar = Convert.ToDouble(value);
                if (speedCar <= 0)
                    throw new BO.BlInvalidArgumentException("Average speed for car must be positive");
                config.AvgSpeedCar = speedCar;
                break;
            case BO.ConfigVariable.AvgSpeedMotorcycle:
                double speedBike = Convert.ToDouble(value);
                if (speedBike <= 0)
                    throw new BO.BlInvalidArgumentException("Average speed for motorcycle must be positive");
                config.AvgSpeedBike = speedBike; // Motorcycle maps to Bike in Config
                break;
            case BO.ConfigVariable.AvgSpeedBicycle:
                double speedBicycle = Convert.ToDouble(value);
                if (speedBicycle <= 0)
                    throw new BO.BlInvalidArgumentException("Average speed for bicycle must be positive");
                config.AvgSpeedBicycle = speedBicycle;
                break;
            case BO.ConfigVariable.AvgSpeedFoot:
                double speedFoot = Convert.ToDouble(value);
                if (speedFoot <= 0)
                    throw new BO.BlInvalidArgumentException("Average speed on foot must be positive");
                config.AvgSpeedOnFoot = speedFoot;
                break;
            case BO.ConfigVariable.RiskRange:
                TimeSpan riskRange = (TimeSpan)value;
                if (riskRange < TimeSpan.Zero)
                    throw new BO.BlInvalidArgumentException("Risk range cannot be negative");
                config.RiskRange = riskRange;
                break;
            case BO.ConfigVariable.MaxDeliveryRange:
                TimeSpan orderTaking = (TimeSpan)value;
                if (orderTaking < TimeSpan.Zero)
                    throw new BO.BlInvalidArgumentException("Order taking time cannot be negative");
                config.OrderTakingTime = orderTaking;
                break;
            case BO.ConfigVariable.InactivityRange:
                TimeSpan inactivity = (TimeSpan)value;
                if (inactivity < TimeSpan.Zero)
                    throw new BO.BlInvalidArgumentException("Inactivity period cannot be negative");
                config.Inactivity = inactivity;
                break;
            default:
                throw new BO.BlInvalidArgumentException($"Invalid configuration variable: {configVarName}");
        }

        AdminManager.SetConfig(config);
    }

    #region Stage 5 - Observer Methods

    /// <summary>
    /// Registers an observer for clock updates.
    /// </summary>
    /// <param name="clockObserver">Action to execute when clock changes.</param>
    public void AddClockObserver(Action clockObserver) =>
        AdminManager.ClockUpdatedObservers += clockObserver;

    /// <summary>
    /// Unregisters an observer for clock updates.
    /// </summary>
    /// <param name="clockObserver">Action to remove.</param>
    public void RemoveClockObserver(Action clockObserver) =>
        AdminManager.ClockUpdatedObservers -= clockObserver;

    /// <summary>
    /// Registers an observer for configuration updates.
    /// </summary>
    /// <param name="configObserver">Action to execute when configuration changes.</param>
    public void AddConfigObserver(Action configObserver) =>
        AdminManager.ConfigUpdatedObservers += configObserver;

    /// <summary>
    /// Unregisters an observer for configuration updates.
    /// </summary>
    /// <param name="configObserver">Action to remove.</param>
    public void RemoveConfigObserver(Action configObserver) =>
        AdminManager.ConfigUpdatedObservers -= configObserver;

    #endregion Stage 5

    #region Stage 7 - Simulator Methods

    /// <summary>
    /// Starts the delivery simulator with specified time interval.
    /// </summary>
    /// <param name="interval">Clock update interval in minutes.</param>
    /// <exception cref="BO.BlInvalidOperationException">Thrown when simulator is already running.</exception>
    public void StartSimulator(int interval)
    {
        try
        {
            AdminManager.Start(interval);
        }
        catch (InvalidOperationException ex)
        {
            throw new BO.BlInvalidOperationException(ex.Message, ex);
        }
        catch (ArgumentException ex)
        {
            throw new BO.BlInvalidArgumentException(ex.Message, ex);
        }
    }

    /// <summary>
    /// Stops the running delivery simulator.
    /// </summary>
    public void StopSimulator()
    {
        AdminManager.Stop();
    }

    /// <summary>
    /// Gets whether the simulator is currently running.
    /// </summary>
    /// <returns>True if simulator is running, false otherwise.</returns>
    public bool IsSimulatorRunning()
    {
        return AdminManager.IsSimulatorRunning;
    }

    /// <summary>
    /// Registers an observer for simulator state changes.
    /// </summary>
    /// <param name="observer">Observer method to be called when simulator state changes.</param>
    public void AddSimulatorStateObserver(Action observer)
    {
        AdminManager.SimulatorStateChanged += observer;
    }

    /// <summary>
    /// Unregisters an observer for simulator state changes.
    /// </summary>
    /// <param name="observer">Observer method to be removed.</param>
    public void RemoveSimulatorStateObserver(Action observer)
    {
        AdminManager.SimulatorStateChanged -= observer;
    }

    #endregion Stage 7
}
