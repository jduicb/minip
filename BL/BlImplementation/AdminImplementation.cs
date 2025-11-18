using BlApi;
using Helpers;

namespace BlImplementation;

/// <summary>
/// Implementation of administrative operations.
/// Provides system configuration, database management, and clock control.
/// </summary>
internal class AdminImplementation : IAdmin
{
    /// <summary>
    /// Resets the entire database to empty state (clears all data).
    /// </summary>
    /// <param name="requesterId">ID of user performing the reset (must be admin)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public void ResetDB(int requesterId)
    {
        // TODO: Add authorization check - verify requesterId is admin
        AdminManager.ResetDB();
    }

    /// <summary>
    /// Initializes the database with sample data for testing/demonstration.
    /// </summary>
    /// <param name="requesterId">ID of user performing initialization (must be admin)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public void InitializeDB(int requesterId)
    {
        // TODO: Add authorization check - verify requesterId is admin
        AdminManager.InitializeDB();
    }

    /// <summary>
    /// Retrieves the current system clock value.
    /// </summary>
    /// <param name="requesterId">ID of user requesting clock (any authenticated user)</param>
    /// <returns>Current system DateTime</returns>
    public DateTime GetClock(int requesterId)
    {
        // TODO: Add authentication check - verify requesterId is valid user
        return AdminManager.Now;
    }

    /// <summary>
    /// Advances the system clock by the specified time unit.
    /// Triggers periodic updates (courier inactivity checks, etc.).
    /// </summary>
    /// <param name="requesterId">ID of user advancing the clock (must be admin)</param>
    /// <param name="timeUnit">Unit of time to advance (Minute, Hour, Day, Week)</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public void AdvanceClock(int requesterId, BO.TimeUnit timeUnit)
    {
        // TODO: Add authorization check - verify requesterId is admin
        var newClock = timeUnit switch
        {
            BO.TimeUnit.Minute => AdminManager.Now.AddMinutes(1),
            BO.TimeUnit.Hour => AdminManager.Now.AddHours(1),
            BO.TimeUnit.Day => AdminManager.Now.AddDays(1),
            BO.TimeUnit.Week => AdminManager.Now.AddDays(7),
            _ => throw new BO.BlInvalidArgumentException($"Invalid time unit: {timeUnit}")
        };

        AdminManager.UpdateClock(newClock);
    }

    /// <summary>
    /// Retrieves all current configuration values for the system.
    /// </summary>
    /// <param name="requesterId">ID of user requesting configuration (any authenticated user)</param>
    /// <returns>Configuration object with all current settings</returns>
    public BO.Config GetConfig(int requesterId)
    {
        // TODO: Add authentication check - verify requesterId is valid user
        return AdminManager.GetConfig();
    }

    /// <summary>
    /// Updates system configuration values (only changed values are applied).
    /// </summary>
    /// <param name="requesterId">ID of user updating configuration (must be admin)</param>
    /// <param name="config">Configuration object with new values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when configuration values are invalid</exception>
    public void SetConfig(int requesterId, BO.Config config)
    {
        // TODO: Add authorization check - verify requesterId is admin
        // TODO: Add validation for configuration values
        AdminManager.SetConfig(config);
    }

    /// <summary>
    /// Gets a specific configuration variable value.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the variable (must be admin)</param>
    /// <param name="configVarName">Name of the configuration variable</param>
    /// <returns>Value of the configuration variable as object</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public object GetConfigVariable(int requesterId, BO.ConfigVariable configVarName)
    {
        // TODO: Add authorization check - verify requesterId is admin
        var config = AdminManager.GetConfig();

        return configVarName switch
        {
            BO.ConfigVariable.CompanyAddress => config.CompanyAddress ?? string.Empty,
            BO.ConfigVariable.MaxDeliveryDistance => config.MaxDeliveryDistance ?? 0.0,
            BO.ConfigVariable.AvgSpeedCar => config.AvgSpeedCar,
            BO.ConfigVariable.AvgSpeedMotorcycle => config.AvgSpeedBike,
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
    /// </summary>
    /// <param name="requesterId">ID of user setting the variable (must be admin)</param>
    /// <param name="configVarName">Name of the configuration variable</param>
    /// <param name="value">New value for the configuration variable</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when value is invalid for the variable</exception>
    public void SetConfigVariable(int requesterId, BO.ConfigVariable configVarName, object value)
    {
        // TODO: Add authorization check - verify requesterId is admin
        // TODO: Add validation for the value based on configVarName type
        
        var config = AdminManager.GetConfig();

        switch (configVarName)
        {
            case BO.ConfigVariable.CompanyAddress:
                config.CompanyAddress = value as string;
                break;
            case BO.ConfigVariable.MaxDeliveryDistance:
                config.MaxDeliveryDistance = Convert.ToDouble(value);
                break;
            case BO.ConfigVariable.AvgSpeedCar:
                config.AvgSpeedCar = Convert.ToDouble(value);
                break;
            case BO.ConfigVariable.AvgSpeedMotorcycle:
                config.AvgSpeedBike = Convert.ToDouble(value);
                break;
            case BO.ConfigVariable.AvgSpeedBicycle:
                config.AvgSpeedBicycle = Convert.ToDouble(value);
                break;
            case BO.ConfigVariable.AvgSpeedFoot:
                config.AvgSpeedOnFoot = Convert.ToDouble(value);
                break;
            case BO.ConfigVariable.RiskRange:
                config.RiskRange = (TimeSpan)value;
                break;
            case BO.ConfigVariable.MaxDeliveryRange:
                config.OrderTakingTime = (TimeSpan)value;
                break;
            case BO.ConfigVariable.InactivityRange:
                config.Inactivity = (TimeSpan)value;
                break;
            default:
                throw new BO.BlInvalidArgumentException($"Invalid configuration variable: {configVarName}");
        }

        AdminManager.SetConfig(config);
    }
}
