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
    /// Gets or sets the manager identifier.
    /// </summary>
    public int ManagerId
    {
        get => Config.ManagerId;
        set => Config.ManagerId = value;
    }

    /// <summary>
    /// Gets or sets the manager password.
    /// </summary>
    public string ManagerPassword
    {
        get => Config.ManagerPassword;
        set => Config.ManagerPassword = value;
    }

    /// <summary>
    /// Gets or sets the company address.
    /// </summary>
    public string? CompanyAddress
    {
        get => Config.CompanyAddress;
        set => Config.CompanyAddress = value;
    }

    /// <summary>
    /// Gets or sets the company latitude coordinate.
    /// </summary>
    public double? Latitude
    {
        get => Config.Latitude;
        set => Config.Latitude = value;
    }

    /// <summary>
    /// Gets or sets the company longitude coordinate.
    /// </summary>
    public double? Longitude
    {
        get => Config.Longitude;
        set => Config.Longitude = value;
    }

    /// <summary>
    /// Gets or sets the maximum delivery distance in kilometers.
    /// </summary>
    public double? MaxDeliveryDistance
    {
        get => Config.MaxDeliveryDistance;
        set => Config.MaxDeliveryDistance = value;
    }

    /// <summary>
    /// Gets or sets the average speed for car deliveries (km/h).
    /// </summary>
    public double AvgSpeedCar
    {
        get => Config.AvgSpeedCar;
        set => Config.AvgSpeedCar = value;
    }

    /// <summary>
    /// Gets or sets the average speed for motorcycle deliveries (km/h).
    /// </summary>
    public double AvgSpeedBike
    {
        get => Config.AvgSpeedBike;
        set => Config.AvgSpeedBike = value;
    }

    /// <summary>
    /// Gets or sets the average speed for bicycle deliveries (km/h).
    /// </summary>
    public double AvgSpeedBicycle
    {
        get => Config.AvgSpeedBicycle;
        set => Config.AvgSpeedBicycle = value;
    }

    /// <summary>
    /// Gets or sets the average speed for on-foot deliveries (km/h).
    /// </summary>
    public double AvgSpeedOnFoot
    {
        get => Config.AvgSpeedOnFoot;
        set => Config.AvgSpeedOnFoot = value;
    }

    /// <summary>
    /// Gets or sets the expected time window for order fulfillment.
    /// </summary>
    public TimeSpan OrderTakingTime
    {
        get => Config.OrderTakingTime;
        set => Config.OrderTakingTime = value;
    }

    /// <summary>
    /// Gets or sets the risk time range before delivery deadline.
    /// </summary>
    public TimeSpan RiskRange
    {
        get => Config.RiskRange;
        set => Config.RiskRange = value;
    }

    /// <summary>
    /// Gets or sets the courier inactivity threshold time.
    /// </summary>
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

