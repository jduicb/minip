namespace Dal;

using System;
using System.Runtime.CompilerServices;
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
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Clock;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Clock = value;
    }

    /// <summary>
    /// Gets or sets the manager ID.
    /// </summary>
    public int ManagerId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.ManagerId;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.ManagerId = value;
    }

    /// <summary>
    /// Gets or sets the manager password.
    /// </summary>
    public string ManagerPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.ManagerPassword;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.ManagerPassword = value;
    }

    /// <summary>
    /// Gets or sets the company address.
    /// </summary>
    public string? CompanyAddress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.CompanyAddress;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.CompanyAddress = value;
    }

    /// <summary>
    /// Gets or sets the company latitude coordinate.
    /// </summary>
    public double? Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Latitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Latitude = value;
    }

    /// <summary>
    /// Gets or sets the company longitude coordinate.
    /// </summary>
    public double? Longitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Longitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Longitude = value;
    }

    /// <summary>
    /// Gets or sets the maximum delivery distance in kilometers.
    /// </summary>
    public double? MaxDeliveryDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.MaxDeliveryDistance;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.MaxDeliveryDistance = value;
    }

    /// <summary>
    /// Gets or sets the average speed for car deliveries (km/h).
    /// </summary>
    public double AvgSpeedCar
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedCar;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedCar = value;
    }

    /// <summary>
    /// Gets or sets the average speed for motorcycle deliveries (km/h).
    /// </summary>
    public double AvgSpeedBike
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedBike;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedBike = value;
    }

    /// <summary>
    /// Gets or sets the average speed for bicycle deliveries (km/h).
    /// </summary>
    public double AvgSpeedBicycle
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedBicycle;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedBicycle = value;
    }

    /// <summary>
    /// Gets or sets the average speed for on-foot deliveries (km/h).
    /// </summary>
    public double AvgSpeedOnFoot
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedOnFoot;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedOnFoot = value;
    }

    /// <summary>
    /// Gets or sets the expected time window for order fulfillment.
    /// </summary>
    public TimeSpan OrderTakingTime
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.OrderTakingTime;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.OrderTakingTime = value;
    }

    /// <summary>
    /// Gets or sets the risk time range before delivery deadline.
    /// </summary>
    public TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.RiskRange;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.RiskRange = value;
    }

    /// <summary>
    /// Gets or sets the courier inactivity threshold time.
    /// </summary>
    public TimeSpan Inactivity
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Inactivity;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Inactivity = value;
    }

    /// <summary>
    /// Resets configuration values to their DAL defaults.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Reset()
    {
        Config.Reset();
    }
}


