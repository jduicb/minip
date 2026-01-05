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

    // Manager credentials
    public int ManagerId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.ManagerId;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.ManagerId = value;
    }

    public string ManagerPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.ManagerPassword;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.ManagerPassword = value;
    }

    // Company location details
    public string? CompanyAddress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.CompanyAddress;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.CompanyAddress = value;
    }

    public double? Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Latitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Latitude = value;
    }

    public double? Longitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.Longitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.Longitude = value;
    }

    public double? MaxDeliveryDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.MaxDeliveryDistance;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.MaxDeliveryDistance = value;
    }

    // Vehicle average speeds
    public double AvgSpeedCar
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedCar;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedCar = value;
    }

    public double AvgSpeedBike
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedBike;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedBike = value;
    }

    public double AvgSpeedBicycle
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedBicycle;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedBicycle = value;
    }

    public double AvgSpeedOnFoot
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.AvgSpeedOnFoot;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.AvgSpeedOnFoot = value;
    }

    // Time ranges
    public TimeSpan OrderTakingTime
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.OrderTakingTime;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.OrderTakingTime = value;
    }

    public TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => Config.RiskRange;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => Config.RiskRange = value;
    }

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

