namespace Dal;

using System;
using DalApi;

/// <summary>
/// Provides DAL-only access to configuration values with no business validations.
/// </summary>
internal class ConfigImplementation : IConfig
{
    /// <summary>
    /// Gets or sets the DAL clock stored in configuration.
    /// </summary>
    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }

    /// <summary>
    /// Gets or sets the DAL maximum range stored in configuration.
    /// </summary>
    public int MaxRange
    {
        get => Config.MaxRange;
        set => Config.MaxRange = value;
    }

    // Manager credentials
    public int ManagerId
 {
        get => Config.ManagerId;
     set => Config.ManagerId = value;
}

    public string ManagerPassword
    {
        get => Config.ManagerPassword;
        set => Config.ManagerPassword = value;
 }

    // Company location details
    public string? CompanyAddress
    {
        get => Config.CompanyAddress;
        set => Config.CompanyAddress = value;
    }

    public double? Latitude
    {
        get => Config.Latitude;
        set => Config.Latitude = value;
    }

    public double? Longitude
    {
        get => Config.Longitude;
        set => Config.Longitude = value;
    }

    public double? MaxDeliveryDistance
    {
        get => Config.MaxDeliveryDistance;
        set => Config.MaxDeliveryDistance = value;
    }

    // Vehicle average speeds
    public double AvgSpeedCar
    {
        get => Config.AvgSpeedCar;
        set => Config.AvgSpeedCar = value;
    }

    public double AvgSpeedBike
    {
        get => Config.AvgSpeedBike;
        set => Config.AvgSpeedBike = value;
    }

    public double AvgSpeedBicycle
    {
        get => Config.AvgSpeedBicycle;
        set => Config.AvgSpeedBicycle = value;
    }

    public double AvgSpeedOnFoot
    {
        get => Config.AvgSpeedOnFoot;
        set => Config.AvgSpeedOnFoot = value;
    }

    // Time ranges
    public TimeSpan OrderTakingTime
 {
     get => Config.OrderTakingTime;
  set => Config.OrderTakingTime = value;
    }

    public TimeSpan RiskRange
    {
        get => Config.RiskRange;
        set => Config.RiskRange = value;
    }

    public TimeSpan Inactivity
    {
  get => Config.Inactivity;
 set => Config.Inactivity = value;
    }

    /// <summary>
    /// Resets configuration values to their DAL defaults.
    /// </summary>
    public void Reset()
    {
        Config.Reset();
    }
}

